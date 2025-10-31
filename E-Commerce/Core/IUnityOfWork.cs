using E_Commerce.Interfaces;
using E_Commerce.Models;
using Microsoft.AspNetCore.DataProtection.Repositories;

namespace E_Commerce.Core
{
    public interface IUnityOfWork : IDisposable
    {

        ICategoryRepository Categories { get; }

        int? Save();


    }   
}
