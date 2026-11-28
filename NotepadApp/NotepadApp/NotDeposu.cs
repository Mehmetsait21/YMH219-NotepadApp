using System.Text.Json;

namespace NotepadApp
{
    public class NotDeposu
    {
        private readonly string dosyaYolu;
        public List<Not> Notlar { get; private set; } = new List<Not>();

        public NotDeposu()
        {
            // Notlar: C:\Users\<kullanıcı>\AppData\Roaming\NotepadApp\notlar.json
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "NotepadApp");
            Directory.CreateDirectory(klasor);
            dosyaYolu = Path.Combine(klasor, "notlar.json");
        }

        // Listeyi JSON'a çevirip dosyaya yazar (serileştirme)
        public void Kaydet()
        {
            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Notlar, secenekler);
            File.WriteAllText(dosyaYolu, json);
        }

        // Dosyayı okuyup listeye çevirir. Sorun yoksa null,
        // sorun varsa kullanıcıya gösterilecek mesajı döndürür.
        public string? Yukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                Notlar = new List<Not>();
                return null; // İlk açılış: dosya henüz yok, hata değil
            }

            try
            {
                string json = File.ReadAllText(dosyaYolu);
                Notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
                return null;
            }
            catch (JsonException)
            {
                // Bozuk dosyanın üzerine yazmadan önce yedeğini al
                File.Copy(dosyaYolu, dosyaYolu + ".bozuk", true);
                Notlar = new List<Not>();
                return "Not dosyası bozuk olduğu için okunamadı. Yedeği alındı, boş liste ile başlatılıyor.";
            }
            catch (IOException ex)
            {
                Notlar = new List<Not>();
                return "Not dosyası okunamadı: " + ex.Message;
            }
        }

        // Tek bir notu düz metin (.txt) olarak dışa aktarır
        public void TxtOlarakAktar(Not not, string yol)
        {
            using (var yazici = new StreamWriter(yol))
            {
                yazici.WriteLine(not.Baslik);
                yazici.WriteLine(new string('-', not.Baslik.Length));
                yazici.WriteLine($"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
                yazici.WriteLine($"Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
                yazici.WriteLine();
                yazici.WriteLine(not.Icerik);
            }
        }
    }
}