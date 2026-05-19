using LolCLI_V2;

namespace LolCLI_teszt
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            Hos teszt = new Hos("Parzival;a mágányos Hős;Fighter;A cél a kulcs! A cél a tojás!;500;100");
            double vart = 1400;
            int szint = 10;
            Assert.Equal(vart, teszt.HpErtek(szint));
        }

        [Fact]
        public void Test2()
        {
            Hos teszt = new Hos("Parzival;a mágányos Hős;Fighter;A cél a kulcs! A cél a tojás!;500;100");
            double vart = 500;
            int szint = 1;
            Assert.Equal(vart, teszt.HpErtek(szint));
        }

        [Fact]
        public void Test3()
        {
            Hos teszt = new Hos("Parzival;a mágányos Hős;Fighter;A cél a kulcs! A cél a tojás!;500;100");
            double vart = 900;
            int szint = 5;
            Assert.Equal(vart, teszt.HpErtek(szint));
        }

        [Fact]
        public void Test4()
        {
            Hos teszt = new Hos("Parzival;a mágányos Hős;Fighter;A cél a kulcs! A cél a tojás!;500;100");
            double vart = 2200;
            int szint = 18;
            Assert.Equal(vart, teszt.HpErtek(szint));
        }
    }
}