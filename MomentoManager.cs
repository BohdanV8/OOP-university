using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class MomentoManager
    {
        private TextEditor _textEditor;
        public MomentoManager(TextEditor textEditor) {
            _textEditor = textEditor;
        }

        private readonly Stack<TextMomento> _undoStack = new Stack<TextMomento>();
        private readonly Stack<TextMomento> _redoStack = new Stack<TextMomento>();
        public void Save() {
            _undoStack.Push(_textEditor.SaveState());
            _redoStack.Clear();
        }
        public bool Undo() {
            if (_undoStack.Count > 0) {
                _redoStack.Push(_textEditor.SaveState());
                var lastState = _undoStack.Pop();
                _textEditor.SetState(lastState.State);
                return true;
            }
            return false;
        }

        public bool Redo() { 
            if (_redoStack.Count > 0) {
                _undoStack.Push(_textEditor.SaveState());
                TextMomento lastState = _redoStack.Pop();
                _textEditor.SetState(lastState.State);
                return true;
            }
            return false;
        }
    }
}
