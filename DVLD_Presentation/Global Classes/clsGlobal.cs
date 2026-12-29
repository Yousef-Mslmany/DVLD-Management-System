using DVLD_Business;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Global_Calsses
{
    public static class clsGlobal
    {
        public static clsUser CurrentUser;


        public static bool RememberUsernameAndPassword(string  Username, string Password)
        {
            try
            {
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();

                string filePath = Path.Combine(currentDirectory, "data.txt");

                if (Username == "")
                {
                    if(File.Exists(filePath))
                    File.Delete(filePath);
                    return true;
                }

                string dataToSave = Username + "#//#" + Password;

                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(dataToSave);
                    return true;
                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            try
            {
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();
                string filePath = Path.Combine(currentDirectory, "data.txt");

                if (!File.Exists(filePath))
                    return false;

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                        string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                        if (result.Length == 2 && !string.IsNullOrWhiteSpace(result[0]))
                        {
                            Username = result[0];
                            Password = result[1];
                            return true;
                        }
                    }
                }
                 return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }
    }
}
