using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class TextEditor
    {
        private string _text = "";
        public void Append(string text)
        {
            _text += text;
        }
        public void SetState(string state)
        {
            _text = state;
        }
        public string GetState() => _text;
        public TextMomento SaveState() => new TextMomento(_text);
    }
}
