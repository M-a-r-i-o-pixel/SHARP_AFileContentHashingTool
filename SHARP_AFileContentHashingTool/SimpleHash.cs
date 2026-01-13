using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;

namespace SHARP_AFileContentHashingTool
{

    
    internal class SimpleHash
    {
        internal static HashAlgorithm alg= MD5.Create();
        internal static void HashFile(string inputPath, string outputPath)
        {
            if (string.IsNullOrEmpty(inputPath) || string.IsNullOrWhiteSpace(inputPath)) throw new Exception("Input path is null or empty.");
            if (string.IsNullOrEmpty(outputPath) || string.IsNullOrWhiteSpace(outputPath)) throw new Exception("Output path is null or empty.");
            if (!File.Exists(inputPath)) throw new Exception("Input file does not exist.");
            if (!File.Exists(outputPath)) throw new Exception("Output file does not exist.");
            
            
            FileStream inputStream= new FileStream(inputPath, FileMode.Open);
            BinaryReader binaryReader = new BinaryReader(inputStream);
            StreamWriter outputStream = new StreamWriter(outputPath);
            while(inputStream.Position < inputStream.Length)
            {
                byte b = binaryReader.ReadByte();
                byte[] aux = new byte[1] { b };
                byte hashedByte = alg.ComputeHash(aux)[0];
                string hexByte = hashedByte.ToString("x2");
                outputStream.Write(hexByte);
            }
            inputStream.Dispose();
            binaryReader.Dispose();
            outputStream.Dispose();

            return;
        }
    };
}
