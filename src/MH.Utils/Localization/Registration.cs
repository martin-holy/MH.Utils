namespace MH.Utils.Localization;

public static class Registration {
  public static void RegisterAll() {
    DB.SimpleDB._loc.Register();
  }
}