using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace BirdsStillSing
{
    /// <summary>A line that the player writes, also with an input method for Chinese. As long as it is open (GameInput.typing) keys are letters, and nothing is played.</summary>
    public class Typing
    {
        /// <summary>What is written, and what an input method is still working on.</summary>
        public string text, under = "";
        /// <summary>Enter was pressed, or Esc.</summary>
        public bool ready, gone;
        /// <summary>Nothing is written while the game is paused.</summary>
        public bool rest;
        readonly int most;
        readonly Keyboard board = Keyboard.current;
        readonly TouchScreenKeyboard glass;
        float busy = -9, again;
        bool erasing;

        /// <param name="most">How wide the line may get: a Chinese character counts 2, a letter 1.</param>
        public Typing(string old, int most)
        {
            this.most = most;
            text = old;
            if (board != null)
            {
                board.onTextInput += Letter;
                board.onIMECompositionChange += Under;
                board.SetIMEEnabled(true);
            }

            if (TouchScreenKeyboard.isSupported)
                glass = TouchScreenKeyboard.Open(old, TouchScreenKeyboardType.Default, false);
        }

        public void Close()
        {
            if (board != null)
            {
                board.onTextInput -= Letter;
                board.onIMECompositionChange -= Under;
                board.SetIMEEnabled(false);
            }

            if (glass != null)
                glass.active = false;
        }

        /// <summary>The window of the input method opens here, counted from the top left.</summary>
        public void At(float x, float y)
        {
            board?.SetIMECursorPosition(new Vector2(x, y));
        }

        /// <summary>One letter. An input method hands over its words this way too, one character after the other.</summary>
        public void Letter(char c)
        {
            if (rest || char.IsControl(c))
                return;
            under = "";
            text = Cut(text + c);
        }

        void Under(IMECompositionString s)
        {
            if (!rest)
                under = s.ToString();
        }

        string Cut(string s)
        {
            int n = 0;
            for (int i = 0; i < s.Length; i++)
            {
                n += s[i] > '\u2E7F' ? 2 : 1;
                if (n > most)
                    return Whole(s.Substring(0, i));
            }

            return s;
        }

        // half a character is none
        static string Whole(string s)
        {
            return s.Length > 0 && char.IsHighSurrogate(s[s.Length - 1]) ? s.Substring(0, s.Length - 1) : s;
        }

        public void Erase()
        {
            if (text.Length > 0)
                text = Whole(text.Substring(0, text.Length - 1));
        }

        /// <summary>The keys that are no letters, once in every frame.</summary>
        public void Read()
        {
            if (rest)
                return;
            if (glass != null)
            {
                text = Cut(glass.text.Replace('\n', ' '));
                if (glass.status == TouchScreenKeyboard.Status.Done)
                    ready = true;
                return;
            }

            if (board == null)
                return;
            float now = Time.unscaledTime;
            if (under.Length > 0)
                busy = now;
            // while a word is being put together, Enter, Esc and Backspace belong to the input method
            if (now - busy < .15f)
                return;
            if (board[Key.Enter].wasPressedThisFrame || board[Key.NumpadEnter].wasPressedThisFrame)
                ready = true;
            if (board[Key.Escape].wasPressedThisFrame)
                gone = true;
            if ((board[Key.LeftCtrl].isPressed || board[Key.RightCtrl].isPressed || board[Key.LeftCommand].isPressed) && board[Key.V].wasPressedThisFrame)
                text = Cut(text + GUIUtility.systemCopyBuffer.Replace('\n', ' ').Replace("\r", ""));
            var back = board[Key.Backspace];
            if (back.wasPressedThisFrame || erasing && back.isPressed && now > again)
            {
                again = now + (erasing ? .04f : .45f);
                erasing = true;
                Erase();
            }
            else if (!back.isPressed)
                erasing = false;
        }
    }
}
