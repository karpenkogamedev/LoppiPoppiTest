using _Project.Code.ApplicationContracts;
using _Project.Code.ApplicationLogic.Interfaces;
using _Project.Code.ApplicationLogic.Interfaces.Presentation;
using _Project.Code.ApplicationLogic.Presenters;
using _Project.Code.BusinessLogic.Interfaces;
using _Project.Code.BusinessLogic.Services;
using _Project.Code.DataProviders.Interfaces;
using _Project.Code.DataProviders.Storage;
using _Project.Code.Infrastructure.Logging;
using _Project.Code.MessageBoxLogic.Implementation;
using _Project.Code.MessageBoxContracts.Interfaces;
using Zenject;

namespace _Project.Code.Infrastructure.Installers
{
    public class ServiceInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IExpressionEvaluator>().To<ExpressionEvaluator>().AsSingle();

            Container.Bind<IDataStorage>().To<FileStorage>().AsSingle();
            Container.Bind<IStateService>().To<StateService>().AsSingle();

            Container.Bind<IApplicationLogger>().To<UnityApplicationLogger>().AsSingle();
            Container.Bind<ICalculatorPresenter>().To<CalculatorPresenter>().AsSingle().NonLazy();

            Container.Bind<MessageBoxView>().FromComponentInHierarchy().AsSingle().NonLazy();
            Container.Bind<IMessageBoxService>().To<MessageBoxServiceUGUI>().AsSingle().NonLazy();
        }
    }
}
