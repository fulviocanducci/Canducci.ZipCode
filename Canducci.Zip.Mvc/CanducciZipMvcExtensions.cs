using Canducci.Zip.Interfaces;
using Canducci.Zip.Internals;
using Microsoft.Extensions.DependencyInjection;
namespace Canducci.Zip.Mvc
{
    /// <summary>Provides dependency injection registrations for Canducci ZIP code services.</summary>
    public static class CanducciZipMvcExtensions
    {
        /// <summary>Registers the ZIP code lookup service.</summary>
        /// <param name="service">The service collection.</param>
        /// <returns>The same service collection for chaining.</returns>
        public static IServiceCollection AddZipCode(this IServiceCollection service)
        {
            service.AddHttpClient<IZipCodeLoad, ZipCodeLoad>(configure =>
            {
                configure.BaseAddress = Urls.BaseUrl;
            });
            return service;
        }

        /// <summary>Registers the address lookup service.</summary>
        /// <param name="service">The service collection.</param>
        /// <returns>The same service collection for chaining.</returns>
        public static IServiceCollection AddAddressCode(this IServiceCollection service)
        {
            service.AddHttpClient<IAddressCodeLoad, AddressCodeLoad>(configure =>
            {
                configure.BaseAddress = Urls.BaseUrl;
            });
            return service;
        }

        /// <summary>Registers both ZIP code and address lookup services.</summary>
        /// <param name="service">The service collection.</param>
        /// <returns>The same service collection for chaining.</returns>
        public static IServiceCollection AddZipCodeAndAddressCode(this IServiceCollection service)
        {
            return service
               .AddZipCode()
               .AddAddressCode();
        }
    }
}
