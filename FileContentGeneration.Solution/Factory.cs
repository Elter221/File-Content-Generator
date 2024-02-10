using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileContentGeneration.Solution
{
    public static class Factory
    {
        public static RandomFormatFileGenerator CreatFileGenerator(string workingDirectory, string fileExtension, Func<int, byte[]> generatorContenta, Action<string, byte[]> byteWriter)
            => new RandomFormatFileGenerator(workingDirectory, fileExtension, generatorContenta, byteWriter);
    }
}
