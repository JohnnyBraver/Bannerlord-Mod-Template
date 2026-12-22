using System;
using System.IO;
using System.Xml.Linq;
using TaleWorlds.MountAndBlade;
using Xunit;

namespace ExampleMod.Tests
{
    public class ManifestTests
    {
        [Fact]
        public void ManifestResolvesTheCompiledEntryPoint()
        {
            var root = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "SubModule.xml")).Root!;
            var entry = root.Element("SubModules")!.Element("SubModule")!;
            var assembly = typeof(SubModule).Assembly;
            Assert.Equal(assembly.GetName().Name, (string?)root.Element("Id")!.Attribute("value"));
            Assert.Equal(assembly.GetName().Name + ".dll", (string?)entry.Element("DLLName")!.Attribute("value"));
            var type = assembly.GetType((string)entry.Element("SubModuleClassType")!.Attribute("value")!, true);
            Assert.True(typeof(MBSubModuleBase).IsAssignableFrom(type));
            Assert.NotNull(type!.GetConstructor(Type.EmptyTypes));
            Assert.Equal("v" + assembly.GetName().Version.ToString(3), (string?)root.Element("Version")!.Attribute("value"));
        }
    }
}
