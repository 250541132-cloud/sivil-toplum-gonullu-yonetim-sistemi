using System;
using System.Collections.Generic;
using System.Linq;
using GonulluYonetim.Data;
using GonulluYonetim.Entities;

namespace GonulluYonetim.Services
{
    public class EtkinlikServisi
    {
        private readonly IRepository<Etkinlik> _depo = new Repository<Etkinlik>();

        public List<Etkinlik> Listele() => _depo.Listele().OrderBy(e => e.Baslangic).ToList();

        public Etkinlik Bul(int id) => _depo.Bul(id);

        public void Sil(int id) => _depo.Sil(id);

        public void Kaydet(Etkinlik etkinlik)
        {
            if (string.IsNullOrWhiteSpace(etkinlik.Ad))
                throw new ArgumentException("Etkinlik adı boş bırakılamaz.");
            if (etkinlik.Bitis <= etkinlik.Baslangic)
                throw new ArgumentException("Bitiş saati başlangıçtan sonra olmalı.");
            if (etkinlik.Kontenjan < 1)
                throw new ArgumentException("Kontenjan en az 1 olmalı.");

            if (etkinlik.Id == 0) _depo.Ekle(etkinlik);
            else _depo.Guncelle(etkinlik);
        }
    }
}
