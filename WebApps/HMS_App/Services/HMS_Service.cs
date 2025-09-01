using Blazored.SessionStorage;
using Login_App.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Caching.Distributed;
using TFEntity;

namespace HMS_App.Services
{
    public class HMS_Service : IHMS_Service
    {
        private NavigationManager _navigationManager;
        private IDistributedCache DistributedCache;
        private ISessionStorageService _sessionStorage;
        IHttpContextAccessor _httpContextAccessor;



        public HMS_Service(NavigationManager navigationManager, IDistributedCache distributedCache,
            ISessionStorageService sessionStorage, IHttpContextAccessor httpContextAccessor)
        {
            _navigationManager = navigationManager;
            DistributedCache = distributedCache;
            _sessionStorage = sessionStorage;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task<MySession> GetSessionValueAsync()
        {
            var mSession = new MySession();

            return mSession;
        }


    }






}
