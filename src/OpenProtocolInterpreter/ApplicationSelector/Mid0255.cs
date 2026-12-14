using System;
using System.Collections.Generic;

namespace OpenProtocolInterpreter.ApplicationSelector
{
    /// <summary>
    /// Selector control red lights
    /// <para>
    ///     This message controls the selector red lights.
    ///     The green light can be set (steady), reset (off) or flash.
    ///     A command must be sent for each one of the selector positions (1-8).
    /// </para>
    /// <para>
    ///     Note: This MID only works when the selector is put in external controlled mode and
    ///     this is only possible when the selector is loaded with software 1.20 or later.
    /// </para>
    /// <para>Message sent by: Integrator</para>
    /// <para>Answer: <see cref="Communication.Mid0005"/> Command accepted or <see cref="Communication.Mid0004"/> Command error, Faulty IO device ID</para>
    /// </summary>
    public class Mid0255 : Mid, IApplicationSelector, IIntegrator, IAcceptableCommand, IDeclinableCommand
    {
        public const int MID = 255;

        public IEnumerable<Error> DocumentedPossibleErrors => new Error[] { Error.FaultyIODeviceId };

        [Int32DataFieldDefinition(revision: 1, field: 1, Index = 20, Size = 2)]
        public int DeviceId { get; set; }
        [EnumCollectionDefinition<LightCommand>(revision: 1, field: 2, Index = 24, Size = 8)]
        public List<LightCommand> RedLights { get; set; } = [];

        public Mid0255() : this(new Header()
        {
            Mid = MID,
            Revision = DEFAULT_REVISION
        })
        {

        }

        public Mid0255(Header header) : base(header)
        {
        }

        public override string Pack()
        {
            RedLights ??= [];
            return base.Pack();
        }

        public override Mid Parse(ReadOnlySpan<char> package)
        {
            RedLights ??= [];
            return base.Parse(package);
        }
    }
}
