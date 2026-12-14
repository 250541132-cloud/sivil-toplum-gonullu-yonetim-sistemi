using GonulluYonetim.Data;
using Microsoft.EntityFrameworkCore;

namespace GonulluYonetim.Services
{
    public class UyelikServisi
    {
        public void Basvur(int id) => Calistir($"UPDATE Gonulluler SET ResmiBasvuru = 1 WHERE Id = {id}");

        // Üye türü, veritabanındaki ayırıcı sütunla tutulur
        public void Onayla(int id) =>
            Calistir($"UPDATE Gonulluler SET Discriminator = 'ResmiUye', ResmiBasvuru = 0 WHERE Id = {id} AND ResmiBasvuru = 1");

        public void GonulluyeGec(int id) =>
            Calistir($"UPDATE Gonulluler SET Discriminator = 'Gonullu', ResmiBasvuru = 0 WHERE Id = {id}");

        private static void Calistir(string sql)
        {
            using var db = new AppDbContext();
            db.Database.ExecuteSqlRaw(sql);
        }
    }
}
