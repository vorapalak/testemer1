using Mas.Common.Configuration.Impl;
using Mas.Common.Database.Interface;
using Mas.Xmtr.Ft1600.Models;
using Mas.Xmtr.Ft1600.NicDaq;
using Mas.Xmtr.Ft1600.U700;
using Mas.Xmtr.Ft1600.XmtrDb;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Mas.Xmtr.Ft1600.Tests
{
    public class U700OperationsMoqTests
    {
        private readonly Mock<INIcDaq1600> _mocknicDaq1600;
        private readonly Mock<IMariaDbAction> _mockMariaDbAction;
        public U700OperationsMoqTests()
        {
            _mocknicDaq1600 = new Mock<INIcDaq1600>(MockBehavior.Strict);
            _mockMariaDbAction = new Mock<IMariaDbAction>(MockBehavior.Strict);
        }

        private static FunctionalTest1600Parameters NewBaseRequest() => new FunctionalTest1600Parameters
        {
            ResourceName = "cDAQ1Mod1",
            SwitchNameSuffix = "/port0/line0:3",
            TaskName = "Task",
            LineGrouping = 1,
            NumberSampsPerChannel = 10,
            AutoStart = true,
            Timeout = 1.0,
            DataLayout = true,
            ThreadSleepTime = 10
        };

        [Fact]
        public void Execute_Hart_Success_Path()
        {
            // Arrange
            var req = NewBaseRequest();
            req.OraUUTParams1367 = "COMM_HART";
            req.OraUUTParams7228 = "COMM_HART";
            req.TestString = "1234567A9H12345A1093";

            _mocknicDaq1600.Setup(n => n.Reset(req.ResourceName));
            _mocknicDaq1600.Setup(n => n.ConnectHartCh(It.Is<NIcDaqRequestDto>(d =>
                d.ResourceName == req.ResourceName && d.SwitchName == $"{req.ResourceName}{req.SwitchNameSuffix}")));
            _mocknicDaq1600.Setup(n => n.StopClearTask());
            _mockMariaDbAction.Setup(d => d.GetCommStatusByDisplayName(req.OraUUTParams1367)).Returns(7);
            _mockMariaDbAction.Setup(d => d.SetFieldValueByDisplayNameMBUS(req.OraUUTParams7228, 8715, "R", "1", true, true));

            var sut = new U700Operations(_mocknicDaq1600.Object, _mockMariaDbAction.Object);

            // Act
            sut.Execute(req);

            // Assert
            Assert.Equal(0, sut.ExitCode);
            Assert.Equal("XMTR SWITCH is in HART position", sut.ExitMessage);

            _mocknicDaq1600.VerifyAll();
            _mockMariaDbAction.VerifyAll();
        }

        [Fact]
        public void Execute_Hart_Failure_Path()
        {
            // Arrange
            var req = NewBaseRequest();
            req.OraUUTParams1367 = "COMM_HART";
            req.OraUUTParams7228 = "CH_A";
            req.TestString = "1234567A9H12345A1093";

            _mocknicDaq1600.Setup(n => n.Reset(req.ResourceName));
            _mocknicDaq1600.Setup(n => n.ConnectHartCh(It.IsAny<NIcDaqRequestDto>()));
            _mocknicDaq1600.Setup(n => n.StopClearTask());
            _mockMariaDbAction.Setup(d => d.GetCommStatusByDisplayName(req.OraUUTParams1367)).Returns(0);
            _mockMariaDbAction.Setup(d => d.SetFieldValueByDisplayNameMBUS(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()));


            var sut = new U700Operations(_mocknicDaq1600.Object, _mockMariaDbAction.Object);

            // Act
            sut.Execute(req);

            // Assert
            Assert.Equal(1, sut.ExitCode);
            Assert.Equal("XMTR SWITCH is not in HART position, change the SWITCH position to RIGHT and Retry Test..", sut.ExitMessage);

            _mocknicDaq1600.VerifyAll();
            _mockMariaDbAction.Verify(d => d.SetFieldValueByDisplayNameMBUS(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
        }

        [Fact]
        public void Execute_Modbus_Success_Path()
        {
            // Arrange
            var req = NewBaseRequest();
            req.OraUUTParams1366 = "COMM_MODBUS";
            req.OraUUTParams7228 = "COMM_MODBUS";
            req.TestString = "1234567M9M12345M1093";

            _mocknicDaq1600.Setup(n => n.Reset(req.ResourceName));
            _mocknicDaq1600.Setup(n => n.ConnectModbusCh(It.Is<NIcDaqRequestDto>(d =>
                d.ResourceName == req.ResourceName && d.SwitchName == $"{req.ResourceName}{req.SwitchNameSuffix}")));
            _mocknicDaq1600.Setup(n => n.StopClearTask());
            _mockMariaDbAction.Setup(d => d.GetCommStatusByDisplayName(req.OraUUTParams1366)).Returns(7);
            _mockMariaDbAction.Setup(d => d.SetFieldValueByDisplayNameMBUS(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()));

            var sut = new U700Operations(_mocknicDaq1600.Object, _mockMariaDbAction.Object);

            // Act
            sut.Execute(req);

            // Assert
            Assert.Equal(0, sut.ExitCode);
            Assert.Equal("XMTR SWITCH is in MODBUS position", sut.ExitMessage);

            _mocknicDaq1600.VerifyAll();
            _mockMariaDbAction.VerifyAll();
            _mockMariaDbAction.Verify(d => d.SetFieldValueByDisplayNameMBUS(req.OraUUTParams7228, 8715, "R", It.IsAny<string>(), true, true), Times.Once);
            _mockMariaDbAction.Verify(d => d.SetFieldValueByDisplayNameMBUS(req.OraUUTParams7228, 543, "C", It.IsAny<string>(), true, true), Times.Once);
        }

        [Fact]
        public void Execute_Modbus_Failure_Path()
        {
            // Arrange
            var req = NewBaseRequest();
            req.OraUUTParams1366 = "COMM_MODBUS";
            req.OraUUTParams7228 = "COMM_MODBUS";
            req.TestString = "1234567M9M12345M1093";

            _mocknicDaq1600.Setup(n => n.Reset(req.ResourceName));
            _mockMariaDbAction.Setup(d => d.SetFieldValueByDisplayNameMBUS(req.OraUUTParams7228, 543, "C", "TRUE", true, true));
            _mocknicDaq1600.Setup(n => n.ConnectModbusCh(It.IsAny<NIcDaqRequestDto>()));
            _mocknicDaq1600.Setup(n => n.StopClearTask());
            _mockMariaDbAction.Setup(d => d.GetCommStatusByDisplayName(req.OraUUTParams1366)).Returns(0);

            var sut = new U700Operations(_mocknicDaq1600.Object, _mockMariaDbAction.Object);

            // Act
            sut.Execute(req);

            // Assert
            Assert.Equal(1, sut.ExitCode);
            Assert.Equal("XMTR SWITCH is not in MODBUS position, change the SWITCH position to LEFT and Retry Test.", sut.ExitMessage);

            _mocknicDaq1600.VerifyAll();
            _mockMariaDbAction.Verify(d => d.SetFieldValueByDisplayNameMBUS(req.OraUUTParams7228, 543, "C", "TRUE", true, true), Times.Once);
            _mockMariaDbAction.Verify(d => d.SetFieldValueByDisplayNameMBUS(req.OraUUTParams7228, 8715, "R", It.IsAny<string>(), true, true), Times.Never);
        }

        [Fact]
        public void ServiceExtensions_Register_Singleton()
        {
            // Unkeyed registrations: verify descriptors and lifetimes only
            var services = new ServiceCollection();
            var dbConfiguration = new DbConfiguration
            {
                ConnectionString = "Local Connection string"
            };
            services.AddU700Singleton(dbConfiguration);

            var descriptors = services.ToList();

            var u700Desc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(IU700Operations));
            var nicDaqDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(INIcDaq1600));
            var nicWrapperDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(Mas.Common.DllWrap.Interfaces.INIcWrapper));
            var dbFactoryDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(IDbClientFactory));
            var mysqlRepoDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(IMySqlDbRepository));
            var mariaActionDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(IMariaDbAction));

            Assert.NotNull(u700Desc);
            Assert.NotNull(nicDaqDesc);
            Assert.NotNull(nicWrapperDesc);
            Assert.NotNull(dbFactoryDesc);
            Assert.NotNull(mysqlRepoDesc);
            Assert.NotNull(mariaActionDesc);

            Assert.Equal(ServiceLifetime.Singleton, u700Desc!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, nicDaqDesc!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, nicWrapperDesc!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, dbFactoryDesc!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, mysqlRepoDesc!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, mariaActionDesc!.Lifetime);
        }
    }
}
