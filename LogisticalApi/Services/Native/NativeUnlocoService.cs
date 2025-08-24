using CargowiseLibrary.NativeUnloco;
using LogisticalApi.Models.CargowiseData;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Services.Interface.INative;

namespace LogisticalApi.Services
{
    public class NativeUnlocoService : INativeUnlocoService
    {
        private readonly IMDbNativeUnlocoRepository _nativeUnlocoRepository;
        public NativeUnlocoService(
            IMDbNativeUnlocoRepository nativeUnlocoRepository)
        {
            _nativeUnlocoRepository = nativeUnlocoRepository;
        }
        public CargowiseNativeUnloco CreateOrUpdateNativeUnloco(CargowiseNativeUnloco cargowiseNativeOrganization)
        {
            return _nativeUnlocoRepository.CreateOrUpdateNativeUnloco(cargowiseNativeOrganization);
        }

        public UNLOCOData GetNativeUnlocoByCode(string code)
        {
            throw new System.NotImplementedException();
        }

        IEnumerable<CargowiseNativeUnloco> INativeUnlocoService.GetNativeUnlocos()
        {
            return _nativeUnlocoRepository.GetNativeUnlocos();
        }
        IEnumerable<CargowiseNativeUnloco> INativeUnlocoService.GetNativeUnlocosSearch(string search)
        {
            return _nativeUnlocoRepository.GetNativeUnlocosSearch(search);
        }
    }
}
