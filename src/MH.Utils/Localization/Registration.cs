using MH.Utils.DB.Repositories;

namespace MH.Utils.Localization;

public static class Registration {
  public static void RegisterAll() {
    TreeRepositoryLoc.Register();
    DB.SimpleDB._loc.Register();
  }
}