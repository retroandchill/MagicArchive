using MagicArchive.Formatters;
using MagicArchive.Test.Models;

namespace MagicArchive.Test;

public class UnionTest
{
    [Test]
    public void Foo()
    {
        {
            var one = new AForOne { BaseValue = 10, MyProperty = 99 };
            var two = new AForTwo { BaseValue = 99, MyProperty = 10000 };

            var bin1 = ArchiveSerializer.Serialize((IForExternalUnion)one);
            var bin2 = ArchiveSerializer.Serialize((IForExternalUnion)two);

            var one2 = ArchiveSerializer.Deserialize<IForExternalUnion>(bin1);
            var two2 = ArchiveSerializer.Deserialize<IForExternalUnion>(bin2);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(one2, Is.TypeOf<AForOne>());
                Assert.That(two2, Is.TypeOf<AForTwo>());
            }

            using (Assert.EnterMultipleScope())
            {
                Assert.That(one2, Is.EqualTo(one).UsingPropertiesComparer());
                Assert.That(two2, Is.EqualTo(two).UsingPropertiesComparer());
            }
        }
        {
            var one = new BForOne<DateTime> { NoValue = DateTime.Now, MyProperty = 99 };
            var two = new BForTwo<string> { NoValue = "aaaa", MyProperty = 10000 };

            var bin1 = ArchiveSerializer.Serialize((IGenericsUnion<DateTime>)one);
            var bin2 = ArchiveSerializer.Serialize((IGenericsUnion<string>)two);

            var one2 = ArchiveSerializer.Deserialize<IGenericsUnion<DateTime>>(bin1);
            var two2 = ArchiveSerializer.Deserialize<IGenericsUnion<string>>(bin2);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(one2, Is.TypeOf<BForOne<DateTime>>());
                Assert.That(two2, Is.TypeOf<BForTwo<string>>());
            }

            using (Assert.EnterMultipleScope())
            {
                Assert.That(one2, Is.EqualTo(one).UsingPropertiesComparer());
                Assert.That(two2, Is.EqualTo(two).UsingPropertiesComparer());
            }
        }
    }

    [Test]
    public void Dynamic()
    {
        var f = new DynamicUnionFormatter<IDynamicBase>((0, typeof(Gen1)), (1, typeof(Gen2)));

        ArchiveFormatterRegistry.Register(f);

        var one = new Gen1() { MyProperty = 999 };
        var two = new Gen2() { MyProperty = "aabbbC" };

        var bin1 = ArchiveSerializer.Serialize<IDynamicBase>(one);
        var bin2 = ArchiveSerializer.Serialize<IDynamicBase>(two);

        var d1 = ArchiveSerializer.Deserialize<IDynamicBase>(bin1);
        var d2 = ArchiveSerializer.Deserialize<IDynamicBase>(bin2);

#pragma warning disable NUnit2045
        Assert.That(d1, Is.TypeOf<Gen1>());
        Assert.That(((Gen1)d1).MyProperty, Is.EqualTo(999));
        Assert.That(d2, Is.TypeOf<Gen2>());
        Assert.That(((Gen2)d2).MyProperty, Is.EqualTo("aabbbC"));
#pragma warning restore NUnit2045
    }

    
#if NET11_0_OR_GREATER
    [Test]
    public void Closed()
    {
        var closed1 = new ClosedLeaf1("abcdefg", 123);
        var closed2 = new ClosedLeaf2(0.4, 123.0m);
        
        var bin1 = ArchiveSerializer.Serialize((ClosedClassExample)closed1);
        var bin2 = ArchiveSerializer.Serialize((ClosedClassExample)closed2);

        var c1 = ArchiveSerializer.Deserialize<ClosedClassExample>(bin1);
        var c2 = ArchiveSerializer.Deserialize<ClosedClassExample>(bin2);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(c1, Is.EqualTo(closed1).UsingPropertiesComparer());
            Assert.That(c2, Is.EqualTo(closed2).UsingPropertiesComparer());
        }
    }

    [Test]
    public void StandardCSharpUnion()
    {
        StandardUnion standard1 = new StandardTypeOne
        {
            One = 123,
        };
        StandardUnion standard2 = new StandardTypeTwo
        {
            One = 123,
            Two = 456
        };
        
        var bin1 = ArchiveSerializer.Serialize(standard1);
        var bin2 = ArchiveSerializer.Serialize(standard2);

        var c1 = ArchiveSerializer.Deserialize<StandardUnion>(bin1);
        var c2 = ArchiveSerializer.Deserialize<StandardUnion>(bin2);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(c1, Is.EqualTo(standard1).UsingPropertiesComparer());
            Assert.That(c2, Is.EqualTo(standard2).UsingPropertiesComparer());
        }
    }

    [Test]
    public void UnionWithCollections()
    {
        WithCollections option1 = new List<int> { 1, 2, 3 };
        WithCollections option2 = new HashSet<StandardTypeThree>()
        {
            new()
            {
                One = 3,
            },
            new ()
            {
                One = null
            }
        };
        
        var bin1 = ArchiveSerializer.Serialize(option1);
        var bin2 = ArchiveSerializer.Serialize(option2);

        var c1 = ArchiveSerializer.Deserialize<WithCollections>(bin1);
        var c2 = ArchiveSerializer.Deserialize<WithCollections>(bin2);
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(c1, Is.EqualTo(option1).UsingPropertiesComparer());
            Assert.That(c2, Is.EqualTo(option2).UsingPropertiesComparer());
        }
    }

    [Test]
    public void CustomUnion()
    {
        IntOrBool nullCase = default;
        IntOrBool integerCase = 123;
        IntOrBool boolCase = true;
        
        var bin1 = ArchiveSerializer.Serialize(nullCase);
        var bin2 = ArchiveSerializer.Serialize(integerCase);
        var bin3 = ArchiveSerializer.Serialize(boolCase);

        var c1 = ArchiveSerializer.Deserialize<IntOrBool>(bin1);
        var c2 = ArchiveSerializer.Deserialize<IntOrBool>(bin2);
        var c3 = ArchiveSerializer.Deserialize<IntOrBool>(bin3);
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(c1, Is.EqualTo(nullCase));
            Assert.That(c2, Is.EqualTo(integerCase));
            Assert.That(c3, Is.EqualTo(boolCase));
        }
    }
#endif
}

[Archivable(GenerateType.NoGenerate)]
public partial class IDynamicBase { }

[Archivable]
public partial class Gen1 : IDynamicBase
{
    public int MyProperty { get; set; }
}

[Archivable]
public partial class Gen2 : IDynamicBase
{
    public string? MyProperty { get; set; }
}
