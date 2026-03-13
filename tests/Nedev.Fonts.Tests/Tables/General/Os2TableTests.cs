// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using Nedev.Fonts.Tables.General;
using Xunit;

namespace Nedev.Fonts.Tests.Tables.General
{
    public class OS2TableTests
    {
        [Fact]
        public void ShouldReturnNullWhenTableCouldNotBeFound()
        {
            var writer = new BigEndianBinaryWriter();
            writer.WriteTrueTypeFileHeader();

            using (System.IO.MemoryStream stream = writer.GetStream())
            {
                Assert.Null(OS2Table.Load(new FontReader(stream)));
            }
        }
    }
}
