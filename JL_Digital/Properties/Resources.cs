// Type: JL_Digital.Properties.Resources
// Assembly: JL_Digital, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;


namespace JL_Digital.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
  private static ResourceManager resourceMan;
  private static CultureInfo resourceCulture;

  internal Resources()
  {
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static ResourceManager ResourceManager
  {
    get
    {
      if (JL_Digital.Properties.Resources.resourceMan == null)
        JL_Digital.Properties.Resources.resourceMan = new ResourceManager("JL_Digital.Properties.Resources", typeof (JL_Digital.Properties.Resources).Assembly);
      return JL_Digital.Properties.Resources.resourceMan;
    }
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static CultureInfo Culture
  {
    get => JL_Digital.Properties.Resources.resourceCulture;
    set => JL_Digital.Properties.Resources.resourceCulture = value;
  }
}
