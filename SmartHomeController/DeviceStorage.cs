using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {

        private string filepath;

        public string Filepath
        {
            get { return filepath; }
            set {  filepath = value; }
        }

        // constructor

        public DeviceStorage(string csv_filepath)
        {

            this.filepath = csv_filepath;

        }

        public bool FileExists()
            {
            return File.Exists(filepath);
        }

        public void Load()
        {

            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(filepath);

            foreach (string line in lines)
            { 
                devices.Add(fromCsv(line));
            }

        }

        private SmartDevice fromCsv(string line)
        {
            string[] parts = line.Split(',');

            string type = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            bool on = bool.Parse(parts[3]);

            switch (type)
            {

                case "Light":
                    double brightness = double.Parse(parts[4]);
                    string colour = parts[5];
                    return new SmartLight(brightness, colour, id, name, on); 
                case "speaker":
                    int volume = int.Parse(parts[4]);
                    bool isPlaying = bool.Parse(parts[5]);
                    return new SmartSpeaker(volume, isPlaying, id, name, on);
                case "thermostat":
                    double currentTemp = double.Parse(parts[4]);
                    double targetTemp = double.Parse(parts[5]);
                    return new SmartThermostat(id, name, on, currentTemp, targetTemp);
               

            }


        }


    }
}
