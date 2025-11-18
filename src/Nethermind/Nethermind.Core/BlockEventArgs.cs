// SPDX-FileCopyrightText: 2022 Demerzel Solutions Limited
// SPDX-License-Identifier: LGPL-3.0-only

using System;

namespace Nethermind.Core
{
    public class BlockEventArgs(Block block, ulong processingTime = 0) : EventArgs
    {
        public Block Block { get; } = block;

        /// <summary>
        /// Time taken to process this block in nanoseconds.
        /// Measured from processing start to canonical chain update.
        /// </summary>
        public ulong ProcessingTime { get; } = processingTime;
    }
}

