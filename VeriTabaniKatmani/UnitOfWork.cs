using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeriTabaniKatmani.DbAcces;
using VeriTabaniKatmani.Repositories;
using VeriTabaniKatmani.Repositories.Base;

namespace VeriTabaniKatmani
{
    public class UnitOfWork
    {
        private readonly DatabaseContext context;

        private IDepartmanlarRepository _departmanRepository;
        public IDepartmanlarRepository DepartmanlarRepository
        {
            get
            {
                if (_departmanRepository == null)
                    _departmanRepository = new DepartmanlarRepository(context);
                return _departmanRepository;
            }
        }

        private IPersonellerRepository _personelRepository;
        public IPersonellerRepository PersonellerRepository
        {
            get
            {
                if (_personelRepository == null)
                    _personelRepository = new PersonellerRepository(context);
                return _personelRepository;
            }
        }

        private IKategorilerRepository _kategoriRepository;
        public IKategorilerRepository KategorilerRepository
        {
            get
            {
                if (_kategoriRepository == null)
                    _kategoriRepository = new KategorilerRepository(context);
                return _kategoriRepository;
            }
        }

        private ISatislarRepository _satisRepository;
        public ISatislarRepository SatislarRepository
        {
            get
            {
                if (_satisRepository == null)
                    _satisRepository = new SatislarRepository(context);
                return _satisRepository;
            }
        }

        private IUrunlerRepository _urunRepository;
        public IUrunlerRepository UrunlerRepository
        {
            get
            {
                if (_urunRepository == null)
                    _urunRepository = new UrunlerRepository(context);
                return _urunRepository;
            }
        }

        public UnitOfWork()
        {
            context = new DatabaseContext();
        }
    }
}
