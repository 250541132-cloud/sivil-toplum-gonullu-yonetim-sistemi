using System.Collections.Generic;
using System.Linq;

namespace GonulluYonetim.Data
{
    public interface IRepository<T> where T : class
    {
        List<T> Listele();
        T Bul(int id);
        void Ekle(T kayit);
        void Guncelle(T kayit);
        void Sil(int id);
    }

    public class Repository<T> : IRepository<T> where T : class
    {
        public List<T> Listele()
        {
            using var db = new AppDbContext();
            return db.Set<T>().ToList();
        }

        public T Bul(int id)
        {
            using var db = new AppDbContext();
            return db.Set<T>().Find(id);
        }

        public void Ekle(T kayit)
        {
            using var db = new AppDbContext();
            db.Set<T>().Add(kayit);
            db.SaveChanges();
        }

        public void Guncelle(T kayit)
        {
            using var db = new AppDbContext();
            db.Set<T>().Update(kayit);
            db.SaveChanges();
        }

        public void Sil(int id)
        {
            using var db = new AppDbContext();
            var kayit = db.Set<T>().Find(id);
            if (kayit == null) return;
            db.Set<T>().Remove(kayit);
            db.SaveChanges();
        }
    }
}
