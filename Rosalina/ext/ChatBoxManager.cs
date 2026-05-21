using BuildSoft.VRChat.Osc.Chatbox;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Rosalina.ext
{
    internal class ChatBoxManager
    {
        private readonly Queue<string> _messageQueue = new Queue<string>();
        private readonly object _lock = new object();
        private Thread _workerThread;
        private bool _isRunning;

        public ChatBoxManager()
        {
            Start();
        }

        public void Start()
        {
            _isRunning = true;
            _workerThread = new Thread(ProcessQueue)
            {
                IsBackground = true
            };
            _workerThread.Start();
        }

        public void Stop()
        {
            _isRunning = false;
        }

        public void EnqueueMessage(string message)
        {
            lock (_lock)
            {
                _messageQueue.Enqueue(message);
            }
        }

        private void ProcessQueue()
        {
            while (_isRunning)
            {
                string message = null;
                lock (_lock)
                {
                    if (_messageQueue.Count > 0)
                        message = _messageQueue.Dequeue();
                }
                if (message != null)
                {
                    OscChatbox.SetIsTyping(true);
                    OscChatbox.SendMessage($"[{DateTime.Now.ToShortTimeString()}]:{message}",true);
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
        }
    }
}
