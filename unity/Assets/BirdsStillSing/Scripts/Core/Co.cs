using System;
using System.Collections;
using System.Collections.Generic;

namespace BirdsStillSing
{
    /// <summary>
    /// Runs a story. In an IEnumerator:
    ///   yield return 1.5f;              waits 1.5 seconds
    ///   yield return null;              waits one frame
    ///   yield return Until(() => x);    waits until x is true
    ///   yield return Other();           runs another story first
    /// It is stepped by the game and not by Unity, so a pause stops everything at once.
    /// </summary>
    public class Co
    {
        readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        float wait;
        Func<bool> until;
        public bool done;

        public Co(IEnumerator it)
        {
            stack.Push(it);
        }

        public void Step(float dt)
        {
            if (done)
                return;
            if (wait > 0)
            {
                wait -= dt;
                if (wait > 0)
                    return;
            }

            if (until != null)
            {
                if (!until())
                    return;
                until = null;
            }

            for (int guard = 0; guard < 256; guard++)
            {
                if (stack.Count == 0)
                {
                    done = true;
                    return;
                }

                IEnumerator it = stack.Peek();
                if (!it.MoveNext())
                {
                    if (stack.Count > 0 && stack.Peek() == it)
                        stack.Pop();
                    continue;
                }

                object v = it.Current;
                if (v == null)
                    return;
                if (v is float f)
                {
                    if (f > 0)
                    {
                        wait = f;
                        return;
                    }

                    continue;
                }

                if (v is int n)
                {
                    if (n > 0)
                    {
                        wait = n;
                        return;
                    }

                    continue;
                }

                if (v is Func<bool> u)
                {
                    if (u())
                        continue;
                    until = u;
                    return;
                }

                if (v is IEnumerator e)
                {
                    stack.Push(e);
                    continue;
                }

                return;
            }
        }
    }
}
