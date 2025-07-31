using Quiron.Log.Manager.Constants;

namespace Quiron.Log.Manager
{
    public record struct ViewLogViewModel(
          int Index
        , string Text
        , string Type
        , DateTime Date
        , string EventCode = ""
        , string EventName = ""
        , string UserName= ""
        , string Method = ""
        , string Ip = ""
        , string Key = Codes.DefaultKey
     );
}