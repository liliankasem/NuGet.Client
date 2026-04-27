// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using System;
using System.Text.Json;
using Xunit;

namespace NuGet.Protocol.Plugins.Tests
{
    public class GetServiceIndexResponseTests
    {
        [Fact]
        public void Constructor_ThrowsForUndefinedResponseCode()
        {
            var exception = Assert.Throws<ArgumentException>(
                () => new GetServiceIndexResponse((MessageResponseCode)int.MaxValue, "{}"));

            Assert.Equal("responseCode", exception.ParamName);
        }

        [Fact]
        public void Constructor_ThrowsForNullServiceIndexWhenResponseCodeIsSuccess()
        {
            var exception = Assert.Throws<ArgumentNullException>(
                () => new GetServiceIndexResponse(MessageResponseCode.Success, serviceIndex: null));

            Assert.Equal("serviceIndex", exception.ParamName);
        }

        [Fact]
        public void Constructor_InitializesProperties()
        {
            var serviceIndex = "{}";
            var response = new GetServiceIndexResponse(MessageResponseCode.Success, serviceIndex);

            Assert.Equal(MessageResponseCode.Success, response.ResponseCode);
            Assert.Equal(serviceIndex, response.ServiceIndex);
        }

        [Fact]
        public void JsonSerialization_ReturnsCorrectJson()
        {
            var serviceIndex = "{\"a\":\"b\"}";
            var response = new GetServiceIndexResponse(MessageResponseCode.Success, serviceIndex);

            var json = JsonSerializer.Serialize(response, PluginJsonContext.Default.GetServiceIndexResponse);

            Assert.Equal("{\"ResponseCode\":\"Success\",\"ServiceIndex\":{\"a\":\"b\"}}", json);
        }

        [Fact]
        public void JsonDeserialization_ReturnsCorrectObjectForSuccess()
        {
            var json = "{\"ResponseCode\":\"Success\",\"ServiceIndex\":{\"a\":\"b\"}}";
            var response = JsonSerializer.Deserialize(json, PluginJsonContext.Default.GetServiceIndexResponse)!;

            Assert.Equal(MessageResponseCode.Success, response.ResponseCode);
            Assert.Equal("{\"a\":\"b\"}", response.ServiceIndex);
        }

        [Fact]
        public void JsonDeserialization_ReturnsCorrectObjectForNotFound()
        {
            var json = "{\"ResponseCode\":\"NotFound\"}";
            var response = JsonSerializer.Deserialize(json, PluginJsonContext.Default.GetServiceIndexResponse)!;
            Assert.Equal(MessageResponseCode.NotFound, response.ResponseCode);
            Assert.Null(response.ServiceIndex);
        }

        [Theory]
        [InlineData("{\"ResponseCode\":null}")]
        [InlineData("{\"ResponseCode\":\"\"}")]
        [InlineData("{\"ResponseCode\":\"b\"}")]
        public void JsonDeserialization_ThrowsForInvalidResponseCode(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, PluginJsonContext.Default.GetServiceIndexResponse));
        }

        [Theory]
        [InlineData("{}")]
        [InlineData("{\"ResponseCode\":\"Success\"}")]
        public void JsonDeserialization_ThrowsForNullServiceIndex(string json)
        {
            var exception = Assert.Throws<ArgumentNullException>(
                () => JsonSerializer.Deserialize(json, PluginJsonContext.Default.GetServiceIndexResponse));

            Assert.Equal("serviceIndex", exception.ParamName);
        }
    }
}
