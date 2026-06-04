using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace store.Infrastructure
{
    internal static class PerRequestScope
    {
        public static T Resolve<T>(Func<T> factory) where T : class
        {
            if (HttpContext.Current == null)
                return factory();

            var key = "scope:" + typeof(T).FullName;
            if (HttpContext.Current.Items[key] is T existing)
                return existing;

            var instance = factory();
            HttpContext.Current.Items[key] = instance;
            return instance;
        }
    }

    public class StoreDependencyResolver : IDependencyResolver
    {
        private readonly Dictionary<Type, Func<object>> _singletons = new Dictionary<Type, Func<object>>();
        private readonly Dictionary<Type, Func<object>> _perRequest = new Dictionary<Type, Func<object>>();

        public void RegisterSingleton<T>(Func<T> factory) where T : class
        {
            _singletons[typeof(T)] = () => factory();
        }

        public void RegisterPerRequest<T>(Func<T> factory) where T : class
        {
            _perRequest[typeof(T)] = () => PerRequestScope.Resolve(factory);
        }

        public object GetService(Type serviceType)
        {
            if (serviceType == null)
                return null;

            if (_singletons.TryGetValue(serviceType, out var singletonFactory))
                return singletonFactory();

            if (_perRequest.TryGetValue(serviceType, out var scopedFactory))
                return scopedFactory();

            if (typeof(IController).IsAssignableFrom(serviceType))
                return CreateController(serviceType);

            return null;
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            var service = GetService(serviceType);
            return service == null ? new object[0] : new[] { service };
        }

        private object CreateController(Type controllerType)
        {
            var constructor = controllerType.GetConstructors()
                .OrderByDescending(c => c.GetParameters().Length)
                .FirstOrDefault();

            if (constructor == null)
                return Activator.CreateInstance(controllerType);

            var parameters = constructor.GetParameters()
                .Select(p => GetService(p.ParameterType))
                .ToArray();

            return constructor.Invoke(parameters);
        }
    }
}
