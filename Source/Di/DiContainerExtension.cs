using System;
using UnityEngine;
using Zenject;

namespace DenZ.DevelopmentTools.Di
{
    public static class DiContainerExtension
    {
        public static ConcreteIdBinderGeneric<T> BindPlainInitializable<T>(this DiContainer container) where T : IInitializable
        {
            container.Bind<IInitializable>().To<T>().FromResolve();
            return container.Bind<T>();
        }

        public static ConcreteIdBinderGeneric<T> BindPlainDisposable<T>(this DiContainer container) where T : IDisposable
        {
            container.Bind<IDisposable>().To<T>().FromResolve();
            return container.Bind<T>();
        }

        public static ConcreteIdBinderGeneric<T> BindPlainTickable<T>(this DiContainer container) where T : ITickable
        {
            container.Bind<ITickable>().To<T>().FromResolve();
            return container.Bind<T>();
        }

        public static ConcreteIdBinderGeneric<T> BindPlainInitializableTickable<T>(this DiContainer container) where T : ITickable, IInitializable
        {
            container.Bind<IInitializable>().To<T>().FromResolve();
            container.Bind<ITickable>().To<T>().FromResolve();
            return container.Bind<T>();
        }

        public static void BindMonoBehaviourService<T>(this DiContainer container) where T : Component
        {
            container.Bind<T>()
                     .To<T>()
                     .FromNewComponentOnNewGameObject()
                     .AsSingle()
                     .NonLazy();
        }

        public static void BindMonoBehaviourService<T>(this DiContainer container, Action<InjectContext, T> onInstantiated) where T : Component
        {
            container.Bind<T>()
                     .To<T>()
                     .FromNewComponentOnNewGameObject()
                     .AsSingle()
                     .OnInstantiated(onInstantiated)
                     .NonLazy();
        }
    }
}