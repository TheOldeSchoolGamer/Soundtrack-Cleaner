using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Soundtrack_Cleaner
{
    internal class AudioProcessor
    {
        //Global Variables for each Task in Queue
        private static int chunkSize; //Required Metadata Chunk Size-(8 bytes)
        private static short audioFormat; //Audio Format
        private static short numChannels; //Number of Channels
        private static int sampleRate; //Sample Rate [Hz]
        private static int bitRate; //Bit Rate [Bytes/s] (fs*(bytes/block)
        private static short blockSize; //[Bytes/Block] (not needed for application)
        private static short bitDepth; //Bit Depth [bits/sample]
        private static int dataSize; //Number of Audio Bytes



        /*************************************************************************\
        | Input Argument: List of file locations to be formatted                  |
        |																		  |
        | Output: None                          								  |  
        \*************************************************************************/
        public static void JobQueue(List<string> Tasks, bool[] flags, decimal[] counts)
        {
            foreach (string Task in Tasks)
            {

                MetaSampler(Task); //Update Metadata
                byte[] rawAudio = AudioSampler(Task); //Create byte[] to be made for output.wav
                byte[] newAudio = rawAudio; //In case audio is not modified

                System.Diagnostics.Debug.WriteLine(StartSilenceProbe(rawAudio));
                System.Diagnostics.Debug.WriteLine(EndSilenceProbe(rawAudio));


                if (flags[0]) //Auto Configure: Configure other flags
                {
                    //Is There Silence?
                    bool startSilence = StartSilenceProbe(rawAudio);
                    bool endSilence = EndSilenceProbe(rawAudio);

                    if (startSilence && endSilence) //Cut Both, Loop, and Fade Out
                    {
                        flags[1] = true;
                        flags[2] = true;
                        flags[3] = true;
                        flags[4] = true;
                    } else if (startSilence ^ endSilence) //XOR: Leave Unaltered
                    {
                        flags[1] = false;
                        flags[2] = false;
                        flags[3] = false;
                        flags[4] = false;
                    } else //NOR: Don't Cut, Loop and Fade
                    {
                        flags[1] = false;
                        flags[2] = false;
                        flags[3] = true;
                        flags[4] = true;
                    }

                    int bpm = GuessBPM(rawAudio);
                    if (bpm > 0)
                    {

                    }

                }

                if (flags[1]) //Remove Starting Silence
                {
                    byte[] temp = CutStartSilence(newAudio);
                    newAudio = new byte[temp.Length];
                    newAudio = temp; //resizing array
                }
                if (flags[2]) //Remove Ending Silence
                {
                   byte[] temp = CutEndSilence(newAudio);
                   newAudio = new byte[temp.Length];
                   newAudio = temp; //resizing array
                }
                if (flags[3]) //Loop Audio counts[0] number of times
                {
                    byte[] temp = LoopAudio(newAudio, (int)counts[0]);
                    newAudio = new byte[temp.Length];
                    newAudio = temp;
                }
                


                //Test .wav to verify data integrity
                using (var stream = File.Open(Task + "_NEW.wav", FileMode.Create))
                {
                    using (var writer = new BinaryWriter(stream, Encoding.UTF8, false))
                    {

                        //Adding Format Header
                        foreach (char letter in "RIFF")
                        {
                            writer.Write(letter);
                        }
                        writer.Write(newAudio.Length + 36);
                        foreach (char letter in "WAVEfmt ")
                        {
                            writer.Write(letter);
                        }

                        //Adding Required Metadata
                        writer.Write(chunkSize);
                        writer.Write(audioFormat);
                        writer.Write(numChannels);
                        writer.Write(sampleRate);
                        writer.Write(bitRate);
                        writer.Write(blockSize);
                        writer.Write(bitDepth);

                        //Adding Data Header
                        foreach (char letter in "data")
                        {
                            writer.Write(letter);
                        }
                        writer.Write(newAudio.Length);
                        writer.Write(newAudio);
                    }
                }
            }
        }


        /*************************************************************************\
        | Input Argument: input.wav file										  |
        |																		  |
        | Output: variables of input.wav's formatting							  |  
        \*************************************************************************/
        public static List<string> MetaSampler(string fileName)
        {
            List<string> metaData = new List<string>(); 
            using (var stream = File.Open(fileName, FileMode.Open))
            {
                using (BinaryReader binStream = new BinaryReader(stream, Encoding.UTF8, false))
                {

                    char[] header = new char[4];
                    binStream.Read(header, 0, 4);
                    if (!(new string(header).Substring(0, 4).Equals("RIFF")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        throw new FormatException(Convert.ToString(header));
                    }
                    int fileSize = binStream.ReadInt32();
                    binStream.Read(header, 0, 4);
                    if (!(new string(header).Equals("WAVE")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        throw new FormatException(new string(header));
                    }
                    binStream.Read(header, 0, 4);
                    if (!(new string(header).Equals("fmt ")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        throw new FormatException(new string(header));
                    }

                    //Metadata 
                    //Currently ASSUMES "Standard" Required Metadata Format
                    //    .wav is dumb and does not have a strict definition


                    //Note: A "Block" is a set of simultaneous samples
                    chunkSize = binStream.ReadInt32(); //Required Metadata Chunk Size-(8 bytes)
                    audioFormat = binStream.ReadInt16(); //Audio Format
                    numChannels = binStream.ReadInt16(); //Number of Channels
                    sampleRate = binStream.ReadInt32(); //Sample Rate [Hz]
                    bitRate = binStream.ReadInt32(); //Bit Rate [bytes/s] (fs*(bytes/block)
                    blockSize = binStream.ReadInt16(); //[bytes/block]
                    bitDepth = binStream.ReadInt16(); //Bit Depth [bits/sample]

                    

                    //Check For Optional Metadata
                    binStream.Read(header, 0, 4);
                    if ((new string(header).Equals("LIST"))) //Extra Data Exists?
                    {
                        int listChunkSize = binStream.ReadInt32();
                        //System.Diagnostics.Debug.WriteLine(Convert.ToString(listChunkSize));

                        //Ignore any other Metadata
                        stream.Seek(listChunkSize, SeekOrigin.Current);
                        binStream.Read(header, 0, 4);
                        //System.Diagnostics.Debug.WriteLine(new string(header));

                    }

                    //Check For Required Data Header
                    if (!(new string(header).Equals("data")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        System.Diagnostics.Debug.WriteLine(new string(header));
                        throw new FormatException(new string(header));
                    }


                    dataSize = binStream.ReadInt32(); //Number of Samples
                    int duration = dataSize / bitRate; //Duration in seconds

                    System.Diagnostics.Debug.WriteLine($"{fileSize} - {dataSize} = {fileSize - dataSize}.");



                    //Collating Data for ListView
                    metaData.Add(duration.ToString() + " s"); //designed to be expanded
                    metaData.Add(sampleRate.ToString() + " Hz");
                    metaData.Add(bitDepth.ToString() + "-bit");
                    return metaData;
                }
            }
        }


        public static byte[] AudioSampler(string fileName)
        {
            List<string> metaData = new List<string>();
            using (var stream = File.Open(fileName, FileMode.Open))
            {
                using (BinaryReader binStream = new BinaryReader(stream, Encoding.UTF8, false))
                {
                    char[] header = new char[4];
                    binStream.Read(header, 0, 4);
                    if (!(new string(header).Substring(0, 4).Equals("RIFF")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        throw new FormatException(Convert.ToString(header));
                    }
                    stream.Seek(4, SeekOrigin.Current); //Skip File Size
                    binStream.Read(header, 0, 4);
                    if (!(new string(header).Equals("WAVE")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        throw new FormatException(new string(header));
                    }
                    binStream.Read(header, 0, 4);
                    if (!(new string(header).Equals("fmt ")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        throw new FormatException(new string(header));
                    }

                    //Skip required Metadata
                    stream.Seek(binStream.ReadInt32(), SeekOrigin.Current);


                    //Check For Optional Metadata
                    binStream.Read(header, 0, 4);
                    if ((new string(header).Equals("LIST"))) //Extra Data Exists?
                    {
                        int listChunkSize = binStream.ReadInt32();

                        //Ignore any other Metadata
                        stream.Seek(listChunkSize, SeekOrigin.Current);
                        binStream.Read(header, 0, 4);

                    }

                    //Check For Required Data Header
                    if (!(new string(header).Equals("data")))
                    {
                        System.Diagnostics.Debug.WriteLine("This is not a valid .wav file!");
                        System.Diagnostics.Debug.WriteLine(new string(header));
                        throw new FormatException(new string(header));
                    }


                    int dataSizeNew = binStream.ReadInt32();
                    //Check For Required Data Header
                    if (dataSizeNew != dataSize)
                    {
                        System.Diagnostics.Debug.WriteLine("This is not the same file!" +
                            "\n\tCall \"MetaDataReader\" first.");
                        System.Diagnostics.Debug.WriteLine(dataSize);
                        throw new FormatException(dataSizeNew.ToString());
                    }


                    //aquire raw audio (sizing occurs later)
                    byte[] samples = new byte[dataSize];
                    for (int i = 0; i < dataSize; i++)
                    {
                        samples[i] = binStream.ReadByte();
                        

                    }
                    for (int i = samples.Length-1; i > samples.Length-100; i--)
                    {

                        System.Diagnostics.Debug.Write($"{Convert.ToHexString(samples[i..(i+1)])} ");
                    }
                    System.Diagnostics.Debug.Write("\n");
                    return samples;

                    
                }
            }
            
        }


        /*************************************************************************\
        | Input Argument: byte[] of given .wav						    		  |
        |																		  |
        | Output: byte[] of .wav with meaningful silence removed from the start   |  
        \*************************************************************************/
        public static byte[] CutStartSilence(byte[] samples)
        {
            int silenceThreshold = (int)(Math.Pow(10, -90.0 / 20.0) * Math.Pow(2, bitDepth - 1));
            //System.Diagnostics.Debug.WriteLine(silenceThreshold);

            for (int i = 0; i < samples.Length; i += (bitDepth / 8))
            {

                int convertedSample = 0;
                for (int j = 0; j < (bitDepth / 8); j++)
                {
                    convertedSample += samples[i + j] << (j * 8);
                }
                if (convertedSample > Math.Pow(2, bitDepth - 1)) //If Negative Number
                {
                    convertedSample = Math.Abs(convertedSample - (int)Math.Pow(2, bitDepth));
                }
                if (convertedSample > silenceThreshold)
                {
                    return samples[i..];
                }
            }

            return samples;
        }

        /*************************************************************************\
        | Input Argument: byte[] of given .wav						    		  |
        |																		  |
        | Output: byte[] of .wav with meaningful silence removed from the end 	  |  
        \*************************************************************************/
        public static byte[] CutEndSilence(byte[] samples)
        {
            //for 16-bit: 1; for 32-bit: 67909
            int silenceThreshold = (int)(Math.Pow(10, -90.0 / 20.0) * Math.Pow(2, bitDepth - 1));
            //System.Diagnostics.Debug.WriteLine(silenceThreshold);
            for (int i = samples.Length - (bitDepth / 8); i >= 0; i -= (bitDepth / 8))
            {
                int convertedSample = 0;
                for (int j = 0; j < (bitDepth / 8); j++)
                {
                    convertedSample += samples[i + j] << (j * 8);
                }
                if (convertedSample > Math.Pow(2, bitDepth - 1)) //If Negative Number
                {
                    convertedSample = Math.Abs(convertedSample - (int)Math.Pow(2, bitDepth));
                }
                if (convertedSample > silenceThreshold)
                {
                    if (i != samples.Length - (bitDepth / 8))
                    {
                        return samples[..(i + 1)];
                    } else
                    {
                        break;
                    }
                }
            }


            return samples;
        }


        /*************************************************************************\
        | Input Argument: byte[] of input.wav									  |
        |																		  |
        | Output: larger byte[] of looped audio                 				  |  
        \*************************************************************************/
        public static byte[] LoopAudio(byte[] samples, int loopCount)
        {
            byte[] loopedSamples = new byte[samples.Length*loopCount];
            for (int i = 0; i < loopCount; i++)
            {
                for (int j = 0; j < samples.Length; j++)
                {
                    loopedSamples[(i * (samples.Length-1)) + j] = samples[j];
                }
            }

            return loopedSamples;
        }

        /**************************************************************************
        * Input Argument: byte[] of filtered input.wav						      *
        *																		  *
        * Output: int[] of delimiters between tone, noise, and silence	    	  *  
        **************************************************************************/
        public static int[] NoiseSort(short[] samples)
        {
            short toneThreshold = 1036; //about -30dB for a 16-bit sample
            char state = 's'; //s = silence, n = noise, t = tone

            List<int> delimiters = new List<int>();


            for (int i = 0; i < samples.Length; i++)
            {
                if (samples[i] == 0 && state != 's')
                {
                    Console.WriteLine("silence " + i);
                    state = 's';
                    delimiters.Add(i);
                }
                else if (samples[i] > 0 && samples[i] < toneThreshold && state != 'n')
                {
                    Console.WriteLine("noise " + i + " " + samples[i]);
                    state = 'n';
                    delimiters.Add(i);
                }
                else if (samples[i] >= toneThreshold && state != 't')
                {
                    Console.WriteLine("tone " + i + " " + samples[i]);
                    state = 't';
                    delimiters.Add(i);
                }
            }

            return delimiters.ToArray();

        }



        /**************************************************************************
        * Input Argument: short[] of filtered input.wav, int[] of delimiters      *
        *																		  *
        * Output: string of tones and noises in order of appearance				  *  
        **************************************************************************/
        /*public static string NoiseArrange(short[] samples, int[] delimiters)
        {
            string stateString = "";
            short toneThreshold = 1036; //about -30dB for a 16-bit sample

            for (int i = 1; i < delimiters.Length; i++)
            {

                if (samples[delimiters[i]] == 0)
                {
                    stateString += ",";
                }
                else if (samples[delimiters[i]] > 0 && samples[delimiters[i]] < toneThreshold)
                {
                    stateString += NoiseClassify(
                        samples[delimiters[i - 1]... delimiters[i]]);
                }
                else if (samples[delimiters[i]] >= toneThreshold)
                {
                    short[] tone = samples[delimiters[i - 1]... delimiters[i]];
                    stateString += DetectDTMFTone(tone);
                }
            }

            return stateString;
        }*/

        /*************************************************************************\
        | Input Argument: byte[] of given .wav						    		  |
        |																		  |
        | Output: bool flag of if meaningful silence (>=10ms of >-90dB) at start  |  
        \*************************************************************************/
        public static bool StartSilenceProbe(byte[] samples)
        {
            int silenceLength = sampleRate * blockSize / 100;
            //for 16-bit: 1; for 32-bit: 67909
            int silenceThreshold = (int)(Math.Pow(10, -90.0 / 20.0) * Math.Pow(2, bitDepth - 1));
            //System.Diagnostics.Debug.WriteLine(silenceThreshold);
            
            for (int i = 0; i < silenceLength && i < samples.Length; i += (bitDepth/8))
            {

                int convertedSample = 0;
                for (int j = 0; j < (bitDepth / 8); j++)
                {
                    convertedSample += samples[i + j] << (j * 8);
                }
                if (convertedSample > Math.Pow(2, bitDepth - 1)) //If Negative Number
                {
                    convertedSample = Math.Abs(convertedSample - (int)Math.Pow(2, bitDepth));
                }
                if (convertedSample > silenceThreshold)
                {
                    return false;
                }
            }

            return true;
        }

        /*************************************************************************\
        | Input Argument: byte[] of given .wav						    		  |
        |																		  |
        | Output: bool flag of if meaningful silence (>=10ms of >90dB) at end	  |  
        \*************************************************************************/
        public static bool EndSilenceProbe(byte[] samples)
        {
            int silenceLength = sampleRate * blockSize / 100;
            //System.Diagnostics.Debug.WriteLine(silenceLength);
            //for 16-bit: 1; for 32-bit: 67909
            int silenceThreshold = (int)(Math.Pow(10, -90.0 / 20.0) * Math.Pow(2, bitDepth - 1));
            //System.Diagnostics.Debug.WriteLine(silenceThreshold);
            int stop = samples.Length - silenceLength;
            if (samples.Length < silenceLength)
            {
                stop = 0;
            }
            for (int i = samples.Length - (bitDepth / 8); i >= stop; i -= (bitDepth / 8))
            {
                int convertedSample = 0;
                for (int j = 0; j < (bitDepth / 8); j++)
                {
                    convertedSample += samples[i + j] << (j * 8);
                }
                if (convertedSample > Math.Pow(2, bitDepth - 1)) //If Negative Number
                {
                    convertedSample = Math.Abs(convertedSample - (int)Math.Pow(2, bitDepth));
                }
                if (convertedSample > silenceThreshold)
                {
                    return false;
                }
            }
            
            

            return true;
        }


        /*************************************************************************\
        | Input Argument: byte[] of input.wav									  |
        |																		  |
        | Output: int of predicted BPM of the Song (returns zero is unknown)	  |  
        \*************************************************************************/
        public static int GuessBPM(byte[] samples)
        {
            byte[] absAudio = AbsoluteWaveform(samples);

            return 0;
        }


        /*************************************************************************\
        | Input Argument: byte[] of input.wav									  |
        |																		  |
        | Output: byte[] of rectified and smoothed out short array				  |  
        \*************************************************************************/
        public static byte[] AbsoluteWaveform(byte[] samples)
        {
            byte[] amplitude = new byte[samples.Length];
            for (int i = 0; i < samples.Length; i++)
            {
                amplitude[i] = (byte)(Math.Abs(samples[i]));
            }

            return amplitude;
        }
    }
}