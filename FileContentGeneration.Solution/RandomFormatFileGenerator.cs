using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileContentGeneration.Solution
{
    public class RandomFormatFileGenerator : IRandomFormatFileGenerator
    {
        private readonly string dir;
        private readonly string extension;

        private readonly Func<int, byte[]> generateFileContent;

        private readonly Action<string, byte[]> writeBytesToFile;

        public RandomFormatFileGenerator(string workingDirectory, string fileExtension, Func<int, byte[]> generatorContenta, Action<string, byte[]> byteWriter)
        {
            this.dir = workingDirectory;
            this.extension = fileExtension;
            generateFileContent += generatorContenta;
            writeBytesToFile += byteWriter;

        }

        public string WorkingDirectory => this.dir;

        public string FileExtension => this.extension;

        public void GenerateFiles(int filesCount, int contentLength)
        {
            for (var i = 0; i < filesCount; i++)
            {
                var generatedFileContent = generateFileContent(contentLength);

                var generatedFileName = $"{Guid.NewGuid()}{this.FileExtension}";

                writeBytesToFile(generatedFileName, generatedFileContent);
            }
        }
    }
}
