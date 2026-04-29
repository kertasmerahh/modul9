using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace KPL_MOD9_SE_48_04_103022400036_PAA
{
    public string lang { get; set; } = "en";
    public List<string> methods { get; set; } = new List<string>();
    public ConfirmationConfig confirmation { get; set; } = new ConfirmationConfig();
    public class BankTransferConfig
    {
        internal class Program
        {
            private Config config;
            static void Main(string[] args)
            {
               BankTransferConfig bankTransferConfig = new BankTransferConfig();
               if (bankTransferConfig.readConfig().lang == "en")
               {
                  Console.WriteLine($"“Please insert the amount of money to transfer:");
               }
               else
               {
                  Console.WriteLine($"“Masukkan jumlah uang yang akan di-transfer:");
               }
               
            }
        }
        private void setDefault()
        {
            Config config = new Config();
            config.lang = "en";
            config.transfer = new TransferConfig(25000000, 6500, 15000);
            config.method = new List<string>() { "RTO", "SKN", "RTGS", "BI FAST" },; 
            config.confirmation = new ConfirmationConfig "yes","ya");
        }
        private void readConfig()
        {
            string jsonString = File.ReadAllText("config.json");
            Config config = JsonSerializer.Deserialize<Config>(jsonString);
        }
        private void writeConfig() { 
            Config config = new Config(
                lang: new LangConfig("en"),
                transfer: new TransferConfig(25000000, 6500, 15000),
                method: new List<string>() { "RTO", "SKN", "RTGS", "BI FAST" },  
                confirmation: new ConfirmationConfig("yes", "ya")
            );
            string jsonString = JsonSerializer.Serialize(config);
            File.WriteAllText("config.json", jsonString);
        }
       
    }
    public class LangConfig
    {
        public string lang { get; set; }
        public LangConfig()
        {
        }
        public LangConfig(string lang)
        {
            this.lang = lang;
        }
    }
    public class TransferConfig
    {
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }
        public TransferConfig()
        {

        }
        public TransferConfig(int threshold, int low_fee, int high_fee)
        {
            this.threshold = threshold;
            this.low_fee = low_fee;
            this.high_fee = high_fee;
        }
    }
    public class ConfirmationConfig
    {
        public string en { get; set; }
        public string id { get; set; }
        public ConfirmationConfig()
        {

        }
        public ConfirmationConfig(string en, string id)
        {
            this.en = en;
            this.id = id;
        }
    }
    public class Config
    {
        public string lang { get; set; }
        public List<string> methods { get; set; }
        public ConfirmationConfig confirmation { get; set; }
        public TransferConfig transfer { get; set; }
        public Config(LangConfig lang)
        {

        }
        public Config(string lang, List<string> methods, ConfirmationConfig confirmation, TransferConfig transfer)
        {
            this.lang = lang;
            this.methods = methods;
            this.confirmation = confirmation;
            this.transfer = transfer;
        }
    }
}



//private void displayConfig()
//{
//    string jsonString = File.ReadAllText("config.json");
//    Config config = JsonSerializer.Deserialize<Config>(jsonString);
//    Console.WriteLine($"Lang: {config.lang}");
//    Console.WriteLine("Methods:");
//    foreach (var method in config.methods)
//    {
//        Console.WriteLine($"- {method}");
//    }
//    Console.WriteLine($"Confirmation (en): {config.confirmation.en}");
//    Console.WriteLine($"Confirmation (id): {config.confirmation.id}");
//    Console.WriteLine($"Transfer Threshold: {config.transfer.threshold}");
//    Console.WriteLine($"Transfer Low Fee: {config.transfer.low_fee}");
//    Console.WriteLine($"Transfer High Fee: {config.transfer.high_fee}");
//}