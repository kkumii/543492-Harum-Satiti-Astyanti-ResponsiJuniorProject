using System;
using System.Runtime.Remoting.Channels;

class Proyek
{
    public class Proyek
    {
        public string nama_proyek;
        public string client;
        public int budget;
    }
} 

class Developer
{
    public class Developer
    {
        public string nama_dev;
        public string status_kontrak;
        public int fitur_selesai;
        public int jumlah_bug;
    }

    public int id_proyek
    {
        get { return id_proyek; }
    }
    public int id_dev
    {
        get { return id_dev; }
    }
}