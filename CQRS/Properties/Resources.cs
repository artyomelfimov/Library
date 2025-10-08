using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace CQRS.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class Resources
{
    private static ResourceManager resourceMan;
    private static CultureInfo resourceCulture;

    internal Resources()
    {
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    public static ResourceManager ResourceManager
    {
        get
        {
            if (Properties.Resources.resourceMan == null)
                Properties.Resources.resourceMan = new ResourceManager("Properties.Resources", typeof(Properties.Resources).Assembly);
            return Properties.Resources.resourceMan;
        }
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    public static CultureInfo Culture
    {
        get => Properties.Resources.resourceCulture;
        set => Properties.Resources.resourceCulture = value;
    }

    public static string StrErrorInvalidCommand
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrErrorInvalidCommand), Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorEventHandlerHasNotHandleMethod
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorEventHandlerHasNotHandleMethod), Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorNoCommandHandlerRegistered
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorNoCommandHandlerRegistered), Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorNoQueryHandlerRegistered
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorNoQueryHandlerRegistered), Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorOnCommandHandle
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorOnCommandHandle), Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorOnEventHandle
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorOnEventHandle),     Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorOnEventHandling
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorOnEventHandling), Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorOnQueryHandle
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorOnQueryHandle), Properties.Resources.resourceCulture);
        }
    }

    public static string StrFmtErrorWrongRegisteredEventHandler
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrFmtErrorWrongRegisteredEventHandler), Properties.Resources.resourceCulture);
        }
    }

    public static string StrUnknownPrincipalName
    {
        get
        {
            return Properties.Resources.ResourceManager.GetString(nameof(StrUnknownPrincipalName), Properties.Resources.resourceCulture);
        }
    }
}
