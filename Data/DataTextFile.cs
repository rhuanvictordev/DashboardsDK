using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Roca.Data
{
    public class DataTextFile
    {
        public bool ValidateImport(string fileName, Database database, Type t)
        {
            StreamReader reader = null;
            Stream stream = null;
            List<DataAccess> datas = new List<DataAccess>();
            try
            {
                short lineNumber = 0;
                stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                reader = new StreamReader(stream);
                string line = reader.ReadLine();
                if (line.Contains("OK Apontamento") || line.Contains("NOK"))
                {
                    if (reader != null) reader.Dispose();
                    if (stream != null) stream.Dispose();
                    File.Delete(fileName);
                    throw new Exception("ARQUIVO INVALIDO - 'OK Apontamento Efetuado'");
                }
                else { 
                    while (line != null)
                    {
                        ++lineNumber;
                        DataAccess dataAccess = (DataAccess)Activator.CreateInstance(t);
                        if (dataAccess.FromString(line, lineNumber))
                            datas.Add(dataAccess);
                        line = reader.ReadLine();
                    }
                    reader.Dispose();
                    stream.Dispose();
                }
                var dataAccess2 = (DataAccess)Activator.CreateInstance(t);
                return dataAccess2.Validate(database, datas);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (reader != null) reader.Dispose();
                if (stream != null) stream.Dispose();
            }
            return false;
        }
        public void Import(string fileName, Database database, Type t, bool deleteFile)
        {
            StreamReader reader = null;
            Stream stream = null;

            try
            {
                short lineNumber = 0;
                stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                reader = new StreamReader(stream);
                string line = reader.ReadLine();
                while (line != null)
                {
                    ++lineNumber;
                    DataAccess dataAccess = (DataAccess)Activator.CreateInstance(t);
                    if (t.Name == "PendenciaEntrada")
                    {
                        if (dataAccess.FromString(database, line, lineNumber))
                            dataAccess.Save(database);
                    }
                    else
                    {
                        if (dataAccess.FromString(line, lineNumber))
                            dataAccess.Save(database);
                    }
                    line = reader.ReadLine();
                }
                reader.Dispose();
                stream.Dispose();
                if (deleteFile)
                {
                    string directory = Path.Combine(Path.GetDirectoryName(fileName), "bkp");
                    if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                    string destinationFileName = Path.Combine(directory, Path.GetFileName(fileName));
                    if (File.Exists(destinationFileName)) File.Delete(destinationFileName);
                    File.Move(fileName, destinationFileName);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (reader != null) reader.Dispose();
                if (stream != null) stream.Dispose();
            }
        }

        public void Export(Database database, DataAccess dataAccess, string fileName, bool overwrite)
        {
            StreamWriter writer = null;

            try
            {
                writer = new StreamWriter(fileName, !overwrite);
                IEnumerator enumerator = dataAccess.GetRecords(database);
                enumerator.Reset();
                while (enumerator.MoveNext())
                {
                    writer.WriteLine(enumerator.Current.ToString());
                    writer.Flush();
                }
            }
            finally
            {
                if (writer != null) writer.Dispose();
            }

        }
    }
}
