// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using System;
using System.Text.Json;
using Xunit;
using JsonException = System.Text.Json.JsonException;

namespace NuGet.Protocol.Plugins.Tests
{
    using SemanticVersion = Versioning.SemanticVersion;

    public class MessageTests
    {
        [Fact]
        public void Constructor_InitializesProperties()
        {
            var payload = new { E = 7 };
            var message = MessageUtilities.Create("a", MessageType.Request, MessageMethod.None, payload);

            Assert.Equal("a", message.RequestId);
            Assert.Equal(MessageType.Request, message.Type);
            Assert.Equal(MessageMethod.None, message.Method);
            Assert.Equal("{\"E\":7}", MessageUtilities.SerializePayload(message));
        }

        [Fact]
        public void JsonSerialization_ReturnsCorrectJson()
        {
            var version = new SemanticVersion(major: 1, minor: 2, patch: 3);
            var payload = new HandshakeRequest(protocolVersion: version, minimumProtocolVersion: version);
            var message = MessageUtilities.Create(
                requestId: "a",
                type: MessageType.Request,
                method: MessageMethod.Handshake,
                payload: payload);

            var actualJson = JsonSerializer.Serialize(message, PluginJsonContext.Default.Message);
            var expectedJson = "{\"RequestId\":\"a\",\"Type\":\"Request\",\"Method\":\"Handshake\",\"Payload\":{\"ProtocolVersion\":\"1.2.3\",\"MinimumProtocolVersion\":\"1.2.3\"}}";

            Assert.Equal(expectedJson, actualJson);
        }

        [Fact]
        public void JsonDeserialization_ReturnsCorrectObject()
        {
            var json = "{\"RequestId\":\"a\",\"Type\":\"Request\",\"Method\":\"Handshake\",\"Payload\":{\"ProtocolVersion\":\"1.0.0\",\"MinimumProtocolVersion\":\"1.0.0\"}}";

            var message = JsonSerializer.Deserialize(json, PluginJsonContext.Default.Message);

            Assert.NotNull(message);
            Assert.Equal("a", message.RequestId);
            Assert.Equal(MessageType.Request, message.Type);
            Assert.Equal(MessageMethod.Handshake, message.Method);
            var payload = MessageUtilities.DeserializePayload<HandshakeRequest>(message);
            Assert.Equal(new SemanticVersion(1, 0, 0), payload.ProtocolVersion);
            Assert.Equal(new SemanticVersion(1, 0, 0), payload.MinimumProtocolVersion);
        }

        [Fact]
        public void JsonDeserialization_ThrowsForMissingRequestId()
        {
            var json = "{\"Type\":\"Request\",\"Method\":\"None\",\"Payload\":{\"E\":1}}";

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, PluginJsonContext.Default.Message));
        }

        [Theory]
        [InlineData("{\"RequestId\":null,\"Type\":\"Request\",\"Method\":\"None\",\"Payload\":{\"E\":1}}")]
        [InlineData("{\"RequestId\":\"\",\"Type\":\"Request\",\"Method\":\"None\",\"Payload\":{\"E\":1}}")]
        public void JsonDeserialization_ThrowsForNullOrEmptyRequestId(string json)
        {
            var exception = Assert.Throws<ArgumentException>(
                () => JsonSerializer.Deserialize(json, PluginJsonContext.Default.Message));

            Assert.Equal("requestId", exception.ParamName);
        }

        [Theory]
        [InlineData("{\"RequestId\":\"a\",\"Method\":\"None\"}")]
        [InlineData("{\"RequestId\":\"a\",\"Type\":null,\"Method\":\"None\"}")]
        [InlineData("{\"RequestId\":\"a\",\"Type\":\"\",\"Method\":\"None\"}")]
        [InlineData("{\"RequestId\":\"a\",\"Type\":\"abc\",\"Method\":\"None\"}")]
        public void JsonDeserialization_ThrowsForUndefinedType(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, PluginJsonContext.Default.Message));
        }

        [Theory]
        [InlineData("{\"RequestId\":\"a\",\"Type\":\"Request\"}")]
        [InlineData("{\"RequestId\":\"a\",\"Type\":\"Request\",\"Method\":null}")]
        [InlineData("{\"RequestId\":\"a\",\"Type\":\"Request\",\"Method\":\"\"}")]
        [InlineData("{\"RequestId\":\"a\",\"Type\":\"Request\",\"Method\":\"abc\"}")]
        public void JsonDeserialization_ThrowsForUndefinedMethod(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, PluginJsonContext.Default.Message));
        }

        [Fact]
        public void JsonDeserialization_ThrowsForPayloadParseError()
        {
            var json = "{\"RequestId\":\"a\",\"Type\":\"Request\",\"Method\":\"None\",\"Payload\":{\"E\":}}";

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, PluginJsonContext.Default.Message));
        }
    }
}
