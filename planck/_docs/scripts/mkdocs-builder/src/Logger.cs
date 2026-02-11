
using System.Collections.Generic;

namespace Slb.Planck.MkDocsBuilder
{
    internal class Logger
    {
        private List<string> _errors = new List<string>();

        public List<string> Errors
        {
            get { return _errors; }
        }

        public void AddError(string message)
        {
            _errors.Add(message);
        }
    }
}
