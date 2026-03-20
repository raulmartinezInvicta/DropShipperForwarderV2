using System;
using System.Text;
using System.IO;

namespace Utils
{
    class Logger // v1.1
    {
        // implement static finalizer to write to disk and email the buffer content
        private static Destructor finalize = new Destructor();

        public static bool __isFirstLine { get; private set; }

        private sealed class Destructor
        {
            public string __log_file_path, __eRecipients, __eSubj; // log file path - recipient list (separated by ;) and subject for email delivery
            private StringBuilder __buffer = new StringBuilder();

            private void clearBuffer() { __buffer.Clear(); }

            internal void writeBufferToFile()
            {
                // open a stream and dump the content of the buffer to a file located at filePath
                using (StreamWriter sw = File.AppendText(__log_file_path))
                {
                    sw.Write(__buffer.ToString());
                    sw.Flush();
                }

                __buffer.Clear();
            }

            ~Destructor()
            {
                if (__buffer.Length > 0)
                {
                    // write the log buffer to the file
                    // if an exception occurs during this process, add related information to the buffer so that it will be included in the email attempt
                    try
                    {
                        //writeBufferToFile(); // dump the buffer content to a file
                        if (!__isFirstLine) log("-- LOGGING ENDED --");
                    }
                    catch (Exception e)
                    {
                        addToBuffer(String.Format("ERROR WRITING THE LOG: {0}", e.Message)); // append the error info to the buffer so that it will be sent by the upcoming email delivery attempt
                    }

                    if (__eRecipients == String.Empty) return; // no email recipient was defined so the email notification code will be avoided

                    // send the log buffer to a predefined recipient(s) via email
                    // if the attempt fails, try to append to the log file information related to the problem
                    try
                    {
                        //emailMessaging.sendNotification(__eRecipients, __eSubj, __buffer.ToString());
                    }
                    catch (Exception e)
                    {
                        // attempt to append the email error to the log file
                        clearBuffer(); // clear the buffer - if the attempt to write the log file before succeeded then writing the buffer again will duplicate the info
                        addToBuffer(String.Format("ERROR EMAILING THE LOG: {0}", e.Message)); // add the error message to the clean buffer
                        try
                        {
                            writeBufferToFile(); // try to append the information to the log file
                        }
                        catch (Exception) { } // if the attempt to add the email problem to the log file failed, then there's nothing else to do with the problem
                    }
                }
            }

            internal void addToBuffer(string msg)
            {
                __buffer.AppendLine(String.Format("{0} {1}: {2}", DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString(), msg));
            }
        }

        public static void init(string filePath, string emailRecipients, string emailSubject)
        {
            // init all the internal variables for the buffer handling object
            finalize.__log_file_path = filePath;
            finalize.__eRecipients = emailRecipients;
            finalize.__eSubj = emailSubject;

            __isFirstLine = true;
        }

        public static void init(string filePath) { Logger.init(filePath, "", ""); }

        // log message
        public static void log(string msg)
        {
            if (__isFirstLine)
            {
                finalize.addToBuffer("-- LOGGING STARTED --");
                __isFirstLine = false;
            }

            finalize.addToBuffer(msg);

            finalize.writeBufferToFile();
        }
    }

}
