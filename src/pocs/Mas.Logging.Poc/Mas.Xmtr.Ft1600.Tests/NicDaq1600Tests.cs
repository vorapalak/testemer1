using System;
using System.Collections.Generic;
using System.Linq;
using Mas.Common.DllWrap.Interfaces;
using Mas.Xmtr.Ft1600.Models;
using Mas.Xmtr.Ft1600.NicDaq;
using Moq;
using Xunit;

namespace Mas.Xmtr.Ft1600.Tests
{
    public class NicDaq1600Tests
    {
        private static NIcDaqRequestDto NewBaseRequest() => new NIcDaqRequestDto
        {
            ResourceName = "cDAQ1Mod1",
            TaskName = "Task",
            SwitchName = "cDAQ1Mod1/port0/line0:3",
            AnsiString = "DevAnsi",
            LineGrouping = 1,
            NumberSampsPerChannel = 10,
            AutoStart = true,
            Timeout = 1.0,
            DataLayout = true,
            DataBytes = new List<byte> { 9, 8, 7, 6 }
        };

        [Fact]
        public void NIcConfigure_HappyPath_CallsWrapperInOrder()
        {
            // Arrange
            var req = NewBaseRequest();
            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            var seq = new MockSequence();

            mockWrapper.InSequence(seq).Setup(w => w.CreateTask(req.TaskName)).Returns(0);
            mockWrapper.InSequence(seq).Setup(w => w.CreateChannel(req.SwitchName, req.AnsiString, req.LineGrouping));
            mockWrapper.InSequence(seq).Setup(w => w.StartTask());
            mockWrapper.InSequence(seq).Setup(w => w.WriteDigitalLines(
                req.NumberSampsPerChannel, req.AutoStart, req.Timeout, req.DataLayout, req.DataBytes)).Returns(0);

            var sut = new NicDaq1600(mockWrapper.Object);

            // Act
            sut.NIcConfigure(req);

            // Assert
            mockWrapper.VerifyAll();
        }

        [Fact]
        public void NIcConfigure_NullRequest_Throws()
        {
            // Arrange
            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            var sut = new NicDaq1600(mockWrapper.Object);

            // Act + Assert
            Assert.ThrowsAny<Exception>(() => sut.NIcConfigure(null!));
            mockWrapper.VerifyNoOtherCalls();
        }

        [Fact]
        public void NIcConfigure_MissingTaskName_Throws()
        {
            // Arrange
            var req = NewBaseRequest();
            req.TaskName = "   ";
            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            var sut = new NicDaq1600(mockWrapper.Object);

            // Act + Assert
            Assert.ThrowsAny<Exception>(() => sut.NIcConfigure(req));
            mockWrapper.VerifyNoOtherCalls();
        }

        [Fact]
        public void NIcConfigure_MissingSwitchName_Throws()
        {
            // Arrange
            var req = NewBaseRequest();
            req.SwitchName = "";
            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            var sut = new NicDaq1600(mockWrapper.Object);

            // Act + Assert
            Assert.ThrowsAny<Exception>(() => sut.NIcConfigure(req));
            mockWrapper.VerifyNoOtherCalls();
        }

        [Fact]
        public void Reset_CallsResetDevice()
        {
            // Arrange
            var resource = "cDAQ1Mod1";
            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            mockWrapper.Setup(w => w.ResetDevice(resource)).Returns(0);
            var sut = new NicDaq1600(mockWrapper.Object);

            // Act
            sut.Reset(resource);

            // Assert
            mockWrapper.VerifyAll();
        }

        [Fact]
        public void StopClearTask_CallsStopThenClear()
        {
            // Arrange
            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            var seq = new MockSequence();
            mockWrapper.InSequence(seq).Setup(w => w.StopTask());
            mockWrapper.InSequence(seq).Setup(w => w.ClearTask());
            var sut = new NicDaq1600(mockWrapper.Object);

            // Act
            sut.StopClearTask();

            // Assert
            mockWrapper.VerifyAll();
        }

        [Fact]
        public void ConnectHartCh_SetsExpectedDataBytes_AndConfigures()
        {
            // Arrange
            var req = NewBaseRequest();
            // DataBytes will be overridden by ConnectHartCh
            var expectedBytes = new List<byte> { 0, 0, 1, 1, 0, 0, 0, 0 };

            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            var seq = new MockSequence();
            mockWrapper.InSequence(seq).Setup(w => w.CreateTask(req.TaskName)).Returns(0);
            mockWrapper.InSequence(seq).Setup(w => w.CreateChannel(req.SwitchName, req.AnsiString, req.LineGrouping));
            mockWrapper.InSequence(seq).Setup(w => w.StartTask());
            mockWrapper.InSequence(seq).Setup(w => w.WriteDigitalLines(
                req.NumberSampsPerChannel,
                req.AutoStart,
                req.Timeout,
                req.DataLayout,
                It.Is<IEnumerable<byte>>(b => b != null && b.SequenceEqual(expectedBytes)))).Returns(0);

            var sut = new NicDaq1600(mockWrapper.Object);

            // Act
            sut.ConnectHartCh(req);

            // Assert
            mockWrapper.VerifyAll();
        }

        [Fact]
        public void ConnectModbusCh_SetsExpectedDataBytes_AndConfigures()
        {
            // Arrange
            var req = NewBaseRequest();
            // DataBytes will be overridden by ConnectModbusCh
            var expectedBytes = new List<byte> { 1, 1, 0, 0, 0, 0, 0, 0 };

            var mockWrapper = new Mock<INIcWrapper>(MockBehavior.Strict);
            var seq = new MockSequence();
            mockWrapper.InSequence(seq).Setup(w => w.CreateTask(req.TaskName)).Returns(0);
            mockWrapper.InSequence(seq).Setup(w => w.CreateChannel(req.SwitchName, req.AnsiString, req.LineGrouping));
            mockWrapper.InSequence(seq).Setup(w => w.StartTask());
            mockWrapper.InSequence(seq).Setup(w => w.WriteDigitalLines(
                req.NumberSampsPerChannel,
                req.AutoStart,
                req.Timeout,
                req.DataLayout,
                It.Is<IEnumerable<byte>>(b => b != null && b.SequenceEqual(expectedBytes)))).Returns(0);

            var sut = new NicDaq1600(mockWrapper.Object);

            // Act
            sut.ConnectModbusCh(req);

            // Assert
            mockWrapper.VerifyAll();
        }
    }
}
