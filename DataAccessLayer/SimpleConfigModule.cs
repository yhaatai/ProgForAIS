using Ninject.Modules;
using Core;
using Shared;

namespace DataAccessLayer
{
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IRepository<Sim>>().To<EntityRepository<Sim>>().InSingletonScope();
            Bind<IBLogic>().To<BLogic>().InSingletonScope();
            Bind<ILogic>().To<Logic>().InSingletonScope();
        }
    }
}