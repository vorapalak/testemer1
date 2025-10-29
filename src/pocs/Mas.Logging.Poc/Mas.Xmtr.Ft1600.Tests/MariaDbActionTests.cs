using Mas.Common.Configuration.Impl;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Xmtr.Ft1600.Exceptions;
using Mas.Xmtr.Ft1600.NicDaq;
using Mas.Xmtr.Ft1600.XmtrDb;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Mas.Xmtr.Ft1600.Tests
{
    public class MariaDbActionTests
    {
        private static object CreateStoredProcResponse(IEnumerable<MySqlDbParameter> outputParams)
        {
            var method = typeof(IMySqlDbRepository)
                .GetMethods()
                .First(m => m.Name == "ExecuteStoredProcedure");
            var returnType = method.ReturnType;
            var instance = Activator.CreateInstance(returnType)!;
            var prop = returnType.GetProperty("ResponseParameters");
            if (prop == null)
                throw new InvalidOperationException("ResponseParameters property not found on stored procedure response type.");
            prop.SetValue(instance, outputParams.ToList());
            return instance;
        }

        [Fact]
        public void GetCommStatusByDisplayName_ReturnsScalar_AndPassesParameter()
        {
            // Arrange
            var displayName = "COMM_HART";
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);
            mockRepo
                .Setup(r => r.ExecuteScaler<int>(
                    "Select GET_COMM_CHANNEL_STATUS_BY_DISPLAY_NAME(@val1)",
                    It.Is<MySqlDbParameter>(p => p.Name == "@val1" && (string)p.Value! == displayName)))
                .Returns(7);

            var sut = new MariaDbAction(mockRepo.Object);

            // Act
            var result = sut.GetCommStatusByDisplayName(displayName);

            // Assert
            Assert.Equal(7, result);
            mockRepo.VerifyAll();
        }

        [Fact]
        public void SetFieldValueByDisplayNameMBUS_InvokesStoredProc_WithExpectedParameters()
        {
            // Arrange
            var display = "CH_A"; 
            int addr = 543; 
            string reg = "C"; 
            string value = "TRUE"; 
            bool block = true; 
            bool raise = true;
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);

            IEnumerable<MySqlDbParameter>? captured = null;
            mockRepo
                .Setup(r => r.ExecuteStoredProcedure(
                    "SET_FIELD_VALUE_BY_DISPLAY_NAME_MBUS",
                    It.IsAny<IEnumerable<MySqlDbParameter>>()))
                .Callback<string, IEnumerable<MySqlDbParameter>>((_, ps) => captured = ps)
                .Returns(new MySqlNonQueryResult(
                    new List<MySqlDbParameter> {
                    new MySqlDbParameter
                    {
                        Name = "FP_RESPONSE_STRING",
                        Direction = System.Data.ParameterDirection.Input,
                        Type = MySqlConnector.MySqlDbType.String,
                        Value = display
                    },
                }, 0)
                );

            var sut = new MariaDbAction(mockRepo.Object);

            // Act
            sut.SetFieldValueByDisplayNameMBUS(display, addr, reg, value, block, raise);

            // Assert
            Assert.NotNull(captured);
            var list = captured!.ToList();
            Assert.Contains(list, p => p.Name == "FP_DISPLAY_NAME" && (string)p.Value! == display);
            Assert.Contains(list, p => p.Name == "FP_MBUS_STRT_ADDR" && (int)p.Value! == addr);
            Assert.Contains(list, p => p.Name == "FP_MBUS_REGISTER_OR_COIL" && (string)p.Value! == reg);
            Assert.Contains(list, p => p.Name == "FP_NEW_VALUE" && (string)p.Value! == value);
            Assert.Contains(list, p => p.Name == "FP_BLOCK" && (int)p.Value! == 1);

            // Output params present
            Assert.Contains(list, p => p.Name == "FP_PROPOSED_VALUE_SEQ");
            Assert.Contains(list, p => p.Name == "FP_RESPONSE_CODE");
            Assert.Contains(list, p => p.Name == "FP_RESPONSE_STRING");

            mockRepo.VerifyAll();
        }

        [Fact]
        public void SetFieldValueByDisplayNameMBUS_ThrowsWhenResponseStringEmpty_AndRaiseTrue()
        {
            // Arrange
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);
            mockRepo
                .Setup(r => r.ExecuteStoredProcedure(
                    "SET_FIELD_VALUE_BY_DISPLAY_NAME_MBUS",
                    It.IsAny<IEnumerable<MySqlDbParameter>>()))
                .Returns(new MySqlNonQueryResult(
                    new List<MySqlDbParameter> {
                    new MySqlDbParameter
                    {
                        Name = "FP_RESPONSE_STRING",
                        Direction = System.Data.ParameterDirection.Input,
                        Type = MySqlConnector.MySqlDbType.String,
                        Value = null
                    },
                }, 0));

            var sut = new MariaDbAction(mockRepo.Object);

            // Act + Assert
            Assert.Throws<MariaDbActionException>(() =>
                sut.SetFieldValueByDisplayNameMBUS("CH_A", 8715, "R", "1", true, true));
        }

        [Fact]
        public void SetFieldValueByDisplayNameMBUS_DoesNotThrowWhenRaiseFalse_EvenIfResponseEmpty()
        {
            // Arrange
            var mockRepo = new Mock<IMySqlDbRepository>(MockBehavior.Strict);
            mockRepo
                .Setup(r => r.ExecuteStoredProcedure(
                    "SET_FIELD_VALUE_BY_DISPLAY_NAME_MBUS",
                    It.IsAny<IEnumerable<MySqlDbParameter>>()))
                .Returns(
                new MySqlNonQueryResult(
                    new List<MySqlDbParameter> {
                    new MySqlDbParameter
                    {
                        Name = "FP_RESPONSE_STRING",
                        Direction = System.Data.ParameterDirection.Input,
                        Type = MySqlConnector.MySqlDbType.String,
                        Value = null
                    },
                }, 0));

            var sut = new MariaDbAction(mockRepo.Object);

            // Act + Assert
            var ex = Record.Exception(() =>
                sut.SetFieldValueByDisplayNameMBUS("CH_A", 8715, "R", "1", true, false));
            Assert.Null(ex);
        }

        [Fact]
        public void ServiceExtensions_Register_Scoped()
        {
            // Unkeyed registrations: verify descriptors and lifetimes
            var services = new ServiceCollection();
            var dbConfiguration = new DbConfiguration
            {
                ConnectionString = "Local Connection string"
            };
            services.AddMariaDbScoped(dbConfiguration, "");

            var descriptors = services.ToList();
            var factoryDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(IDbClientFactory));
            var repoDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(IMySqlDbRepository));
            var actionDesc = descriptors.FirstOrDefault(d => d.ServiceType == typeof(IMariaDbAction));
            Assert.NotNull(factoryDesc);
            Assert.NotNull(repoDesc);
            Assert.NotNull(actionDesc);
            Assert.Equal(ServiceLifetime.Scoped, factoryDesc!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, repoDesc!.Lifetime);
            Assert.Equal(ServiceLifetime.Scoped, actionDesc!.Lifetime);

            // Keyed registrations: verify scoped behavior and resolution
            var servicesKeyed = new ServiceCollection();
            servicesKeyed.AddMariaDbScoped(dbConfiguration, "MyKey");
            var provider = servicesKeyed.BuildServiceProvider();
            using var scope1 = provider.CreateScope();
            using var scope2 = provider.CreateScope();

            var a1 = scope1.ServiceProvider.GetRequiredKeyedService<IMariaDbAction>("MyKey");
            var a2 = scope1.ServiceProvider.GetRequiredKeyedService<IMariaDbAction>("MyKey");
            var a3 = scope2.ServiceProvider.GetRequiredKeyedService<IMariaDbAction>("MyKey");
            Assert.Same(a1, a2);
            Assert.NotSame(a1, a3);
        }
    }
}
