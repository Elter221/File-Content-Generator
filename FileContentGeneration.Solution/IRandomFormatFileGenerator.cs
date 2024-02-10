using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileContentGeneration.Solution
{
    internal interface IRandomFormatFileGenerator
    {
        public string WorkingDirectory { get; }

        public string FileExtension { get; }

        public void GenerateFiles(int filesCount, int contentLength);
    }
}
