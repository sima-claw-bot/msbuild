// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Threading;
using Microsoft.Build.Shared;
using Shouldly;
using Xunit;
using Xunit.Abstractions;

namespace Microsoft.Build.UnitTests.BackEnd
{
    /// <summary>
    /// Tests for the ThreadPrioritySetFailure resource string (MSB4281).
    /// </summary>
    public class ThreadPrioritySetFailureResource_Tests
    {
        private readonly ITestOutputHelper _output;

        public ThreadPrioritySetFailureResource_Tests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void ThreadPrioritySetFailureResourceExists()
        {
            string resource = ResourceUtilities.GetResourceString("ThreadPrioritySetFailure");

            resource.ShouldNotBeNullOrEmpty();
            _output.WriteLine($"Resource string: {resource}");
        }

        [Fact]
        public void ThreadPrioritySetFailureResourceContainsMSB4281Code()
        {
            string message = ResourceUtilities.FormatResourceStringStripCodeAndKeyword(
                out string? code,
                out string? helpKeyword,
                "ThreadPrioritySetFailure",
                ThreadPriority.AboveNormal);

            code.ShouldBe("MSB4281");
            _output.WriteLine($"Code: {code}, Message: {message}");
        }

        [Fact]
        public void ThreadPrioritySetFailureResourceFormatsThreadPriorityArgument()
        {
            string message = ResourceUtilities.FormatResourceStringStripCodeAndKeyword(
                out string? code,
                out string? helpKeyword,
                "ThreadPrioritySetFailure",
                ThreadPriority.BelowNormal);

            message.ShouldContain("BelowNormal");
            _output.WriteLine($"Formatted message: {message}");
        }

        [Theory]
        [InlineData(ThreadPriority.Lowest)]
        [InlineData(ThreadPriority.BelowNormal)]
        [InlineData(ThreadPriority.Normal)]
        [InlineData(ThreadPriority.AboveNormal)]
        [InlineData(ThreadPriority.Highest)]
        public void ThreadPrioritySetFailureResourceFormatsAllPriorityValues(ThreadPriority priority)
        {
            string message = ResourceUtilities.FormatResourceStringStripCodeAndKeyword(
                out string? code,
                out string? helpKeyword,
                "ThreadPrioritySetFailure",
                priority);

            code.ShouldBe("MSB4281");
            message.ShouldContain(priority.ToString());
            _output.WriteLine($"Priority: {priority}, Message: {message}");
        }
    }
}
