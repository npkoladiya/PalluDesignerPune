using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;
using System.Threading;

using System.Drawing;
using static CH341A_Programmer.CH347DLL;
using System.Reflection;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ProgressBar = System.Windows.Forms.ProgressBar;
using GithubDEvelopedCode;


namespace CH341A_Programmer
{
    public class UsbManager
    {
        //FLASH 配置状态寄存器地址
        public static byte WRITE_ENABLE = 0X06; //写使能
        public static byte WRITE_DISABLE = 0X04;    //写禁止
        public static byte READ_STATUS_REG1 = 0X05; //读状态寄存器
        public static byte READ_STATUS_REG2 = 0X35; //读状态寄存器
        public static byte READ_DATA = 0X03;    //读字节
        public static byte EWSR = 0X50;    //使能写状态寄存器
        public static byte FAST_READ = 0X0B;    //快读指令
        public static byte PAGE_PROGRAM = 0X02; //Byte Prog Mode
        public static byte SECTOR_ERASE_4K = 0X20;  //Erase 4 KByte of memory array
        public static byte BLOCK_ERASE_32K = 0X52; //Erase 32 KByte block of memory array
        public static byte BLOCK_ERASE_64K = 0XD8;  //Erase 64 KByte block of memory array
        public static byte CHIP_ERASE = 0XC7;   //擦除整个FLASH芯片

        public static bool IsRunning = false;
        //public static bool IsConnected = false;
        public static int ConnectedProgrammer = -1;

        public static bool UpdateStatus = false;

        public static uint I2C_Speed = 1;
        public static byte SPI_Speed = 0;

        public static DateTime Start = DateTime.Now;

        delegate void SetProgressCallback(ProgressBar pb, int value);
        delegate void SetLabelCallback(ToolStrip ts, ToolStripLabel label, string text);

        public static void memset(byte[] buf, byte val, int size)
        {
            int i;
            for (i = 0; i < size; i++)
                buf[i] = val;
        }

        public static void memcpy(byte[] dst, int dst_offst, byte[] src, int src_offst, uint len)
        {
            for (int i = 0; i < len; i++)
            {
                dst[dst_offst++] = src[src_offst++];
            }

        }

        // Not being used anymore as support of CH347
        /*
        public static bool IsProgrammerConnected()
        {
            bool result = false;

            IntPtr ptr = CH341DLL.CH341OpenDevice(0);

            result = ptr.ToInt32() == -1 ? false : true;

            CH341DLL.CH341CloseDevice(0);

            IsConnected = result;

            return result;
        }
        */

        public static int GetConnectedProgrammer()
        {
            int result = -1;

            IntPtr ptr = CH347DLL.CH347OpenDevice(0);

            int ptrID = ptr.ToInt32();

            if (ptrID > 0)
            {
                result = 7;
                CH347DLL.CH347CloseDevice(0);
            }
            else
            {
                ptr = CH341DLL.CH341OpenDevice(0);
                ptrID = ptr.ToInt32();

                if (ptrID > 0)
                {
                    result = 1;
                    CH341DLL.CH341CloseDevice(0);
                }
            }

            ConnectedProgrammer = result;

            return result;
        }

        public static byte[] ReadI2CChip(int chipSize, int addressType, int pageSize, ProgressBar pb, Label lbl_Operations)
        {
            IsRunning = true;
            if (ConnectedProgrammer == 1)
                CH341DLL.CH341OpenDevice(0);
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347OpenDevice(0);
                bool r = CH347DLL.CH347I2C_Set(0, I2C_Speed);
            }

            MemoryStream ms = new MemoryStream();

            int bytesRead = 0;
            byte[] buffer = new byte[pageSize];
            long address = 0;

            if (pageSize > buffer.Length)
                pageSize = buffer.Length;
            if (pageSize < 1)
                pageSize = 1;
            if (pageSize > chipSize)
                pageSize = chipSize;

            if (pb != null)
            {
                pb.Maximum = chipSize / pageSize;
                pb.Value = 0;
            }

            while (address < chipSize)
            {
                if (pageSize > chipSize - address)
                    pageSize = (int)(chipSize - address);

                bytesRead = bytesRead + ReadI2CBlock(addressType, address, buffer, pageSize);
                ms.Write(buffer, 0, pageSize);

                address += pageSize;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                       // lbl_Status.Text = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }
            }

            if (ConnectedProgrammer == 1)
                CH341DLL.CH341CloseDevice(0);
            else if (ConnectedProgrammer == 7)
                CH347DLL.CH347CloseDevice(0);

            IsRunning = false;

           // lbl_Status.Text = "Reading finished.";

            return ms.ToArray();
        }

        public static int ReadI2CBlock(int addressType, long address, byte[] buffer, int pageSize)
        {
            byte I2C_CHIP_ADDRESS = 0x50;

            byte slaveAddr = 0x50;
            byte[] dataAddr = new byte[2];
            int dataAddrBytes = 1;

            ushort number = Convert.ToUInt16(address);
            byte upper = (byte)((number & 0xFF00) >> 8);
            byte lower = (byte)(number & 0x00FF);

            if (addressType == 0)
            {
                slaveAddr = 0;
                slaveAddr = (byte)(lower << 1);
                dataAddr[0] = 0;
            }
            else if (addressType == 1)
            {
                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 2)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 3)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);
                if (Tools.IsBitSet(upper, 1))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 2);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 2);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 4)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);
                if (Tools.IsBitSet(upper, 1))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 2);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 2);
                if (Tools.IsBitSet(upper, 2))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 3);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 3);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 5)
            {
                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
                dataAddr[1] = upper;
                dataAddrBytes = 2;
            }
            else if (addressType == 6)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
                dataAddr[1] = upper;
                dataAddrBytes = 2;
            }

            slaveAddr = (byte)(slaveAddr << 1);

            return ReadI2CCommand(0, slaveAddr, dataAddr, dataAddrBytes, buffer, pageSize);
        }

        public static int ReadI2CCommand(uint mIndex, byte SlaveAddr, byte[] DataAddr, int dataAddrBytes, byte[] readData, int readLen)
        {
            int result = 0;

            uint writeLen = 0;
            byte[] writeData = new byte[4];
            memset(writeData, 0xFF, 4);
            writeData[0] = SlaveAddr;
            writeData[1] = DataAddr[0];
            if (dataAddrBytes > 1)
            {
                writeData[1] = DataAddr[1];
                writeData[2] = DataAddr[0];
            }
            writeLen = (uint)(dataAddrBytes + 1);
            if (ConnectedProgrammer == 1)
            {
                if (CH341DLL.CH341StreamI2C(mIndex, writeLen, writeData, (uint)readLen, readData))
                    result = readLen;
            }
            else if (ConnectedProgrammer == 7)
            {
                if (CH347DLL.CH347StreamI2C(mIndex, writeLen, writeData, (uint)readLen, readData))
                    result = readLen;
            }

            return result;
        }

        public static void WriteI2CChip(Stream dataStream, int chipSize, int addressType, int pageSize, ProgressBar pb, Label lbl_Operations)
        {
            IsRunning = true;
            if (ConnectedProgrammer == 1)
                CH341DLL.CH341OpenDevice(0);
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347OpenDevice(0);
                CH347DLL.CH347I2C_Set(0, I2C_Speed);
            }

            dataStream.Position = 0;

            int bytesRead = 0;
            int bytesWrite = 0;
            byte[] buffer = new byte[pageSize];
            long address = 0;

            if (pb != null)
            {
                pb.Maximum = chipSize / pageSize;
                pb.Value = 0;
            }

            while (address < chipSize)
            {
                if (pageSize > chipSize - address)
                    pageSize = (int)(chipSize - address);

                bytesRead = dataStream.Read(buffer, 0, pageSize);

                bytesWrite = bytesWrite + WriteI2CBlock(addressType, address, buffer, pageSize);

                address += pageSize;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                       // lbl_Status.Text = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }

                // 24 Series need 10 to 20 ms write time, so delay 10 ms
                if (ConnectedProgrammer == 1)
                    CH341DLL.CH341SetDelaymS(0, 10);
                else if (ConnectedProgrammer == 7)
                    CH347DLL.CH347I2C_SetDelaymS(0, 10);
            }

            if (ConnectedProgrammer == 1)
                CH341DLL.CH341CloseDevice(0);
            else if (ConnectedProgrammer == 7)
                CH347DLL.CH347CloseDevice(0);

            IsRunning = false;

            //lbl_Status.Text = "Writing finished.";
        }

        public static int WriteI2CBlock(int addressType, long address, byte[] buffer, int pageSize)
        {
            byte I2C_CHIP_ADDRESS = 0x50;

            byte slaveAddr = 0x50;
            byte[] dataAddr = new byte[2];
            int dataAddrBytes = 1;

            ushort number = Convert.ToUInt16(address);
            byte upper = (byte)((number & 0xFF00) >> 8);
            byte lower = (byte)(number & 0x00FF);

            if (addressType == 0)
            {
                slaveAddr = 0;
                slaveAddr = (byte)(lower << 1);
                dataAddr[0] = 0;
            }
            else if (addressType == 1)
            {
                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 2)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 3)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);
                if (Tools.IsBitSet(upper, 1))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 2);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 2);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 4)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);
                if (Tools.IsBitSet(upper, 1))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 2);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 2);
                if (Tools.IsBitSet(upper, 2))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 3);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 3);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
            }
            else if (addressType == 5)
            {
                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
                dataAddr[1] = upper;
                dataAddrBytes = 2;
            }
            else if (addressType == 6)
            {
                if (Tools.IsBitSet(upper, 0))
                    I2C_CHIP_ADDRESS = Tools.SetBit(I2C_CHIP_ADDRESS, 1);
                else
                    I2C_CHIP_ADDRESS = Tools.ClearBit(I2C_CHIP_ADDRESS, 1);

                slaveAddr = I2C_CHIP_ADDRESS;
                dataAddr[0] = lower;
                dataAddr[1] = upper;
                dataAddrBytes = 2;
            }

            slaveAddr = (byte)(slaveAddr << 1);

            return WriteI2CCommand(0, slaveAddr, dataAddr, dataAddrBytes, buffer, pageSize);
        }

        public static int WriteI2CCommand(uint mIndex, byte SlaveAddr, byte[] DataAddr, int dataAddrBytes, byte[] writeData, int writeLen)
        {
            int result = 0;

            byte[] usbData = new byte[writeLen + dataAddrBytes + 1];
            usbData[0] = SlaveAddr;
            usbData[1] = DataAddr[0];
            if (dataAddrBytes > 1)
            {
                usbData[1] = DataAddr[1];
                usbData[2] = DataAddr[0];
            }
            memcpy(usbData, dataAddrBytes + 1, writeData, 0, (uint)writeLen);
            uint usbLen = (uint)(writeLen + dataAddrBytes + 1);
            byte[] readData = new byte[256];
            memset(readData, 0x00, 256);

            if (ConnectedProgrammer == 1)
            {
                if (CH341DLL.CH341StreamI2C(mIndex, usbLen, usbData, 0, readData))
                    result = writeLen;
            }
            else if (ConnectedProgrammer == 7)
            {
                if (CH347DLL.CH347StreamI2C(mIndex, usbLen, usbData, 0, readData))
                    result = writeLen;
            }

            return result;
        }

        //public static string[] ReadSPIChipID()
        //{
        //    string[] result = null;

        //    if (ConnectedProgrammer == 1)
        //        result = ReadSPIChipID341();
        //    else if (ConnectedProgrammer == 7)
        //        result = ReadSPIChipID347();

        //    return result;
        //}
        //public static string[] ReadSPIChipID341()
        //{
        //    string[] strId = new string[4];

        //    ChipId id = new ChipId();

        //    IsRunning = true;
        //    CH341DLL.CH341OpenDevice(0);

        //    StartSpiMode25();
        //    id = ReadIdSpiMode25();
        //    StopSpiMode25();

        //    CH341DLL.CH341CloseDevice(0);
        //    IsRunning = false;

        //    strId[0] = Tools.ByteToHexString(id.ID9FH);
        //    strId[1] = Tools.ByteToHexString(id.ID90H);
        //    strId[2] = Tools.ByteToHexString(id.IDABH);
        //    strId[3] = Tools.ByteToHexString(id.ID15H);

        //    return strId;
        //}

        //public static string[] ReadSPIChipID347()
        //{
        //    string[] strId = new string[4];

        //    ChipId id = new ChipId();

        //    IsRunning = true;
        //    CH347DLL.CH347OpenDevice(0);

        //    if (!CH347Init())
        //        return null;

        //    id = ReadIdSpiMode25();

        //    CH347DLL.CH347CloseDevice(0);
        //    IsRunning = false;

        //    strId[0] = Tools.ByteToHexString(id.ID9FH);
        //    strId[1] = Tools.ByteToHexString(id.ID90H);
        //    strId[2] = Tools.ByteToHexString(id.IDABH);
        //    strId[3] = Tools.ByteToHexString(id.ID15H);

        //    return strId;
        //}

        /*
        public static void StartSpiMode25()
        {
            if (ConnectedProgrammer == 1)
                StartSpiMode25CH341();
            else if (ConnectedProgrammer == 7)
                StartSpiMode25CH347();
        }
        */

        public static void StartSpiMode25()
        {
            CH341DLL.CH341SetStream(0, 0x81);

            CH341DLL.CH341SetDelaymS(0, 50);

            SPIWrite(1, 0, 1, new byte[] { 0xAB });
            //SPIWrite(1, new byte[] { 0xAB });

            CH341DLL.CH341SetDelaymS(0, 2);
        }

        /*
        public static void StartSpiMode25CH347()
        {
            SPIWrite(1, 0, 1, new byte[] { 0xAB });
        }
        */

        public static void StopSpiMode25()
        {
            CH341DLL.CH341Set_D5_D0(0, 0, 0);
        }

        //public static ChipId ReadIdSpiMode25()
        //{
        //    ChipId id = new ChipId();

        //    byte[] buffer = new byte[4];
        //    int result;

        //    // Read 9F
        //    buffer[0] = 0x9F;
        //    SPIWrite(0, 0, 1, buffer);
        //    memset(buffer, 0xFF, 4);
        //    result = SPIRead(1, 0, 3, ref buffer);
        //    memcpy(id.ID9FH, 0, buffer, 0, 3);

        //    // Read 90
        //    memset(buffer, 0x00, 4);
        //    buffer[0] = 0x90;
        //    SPIWrite(0, 0, 4, buffer);
        //    result = SPIRead(1, 0, 2, ref buffer);
        //    memcpy(id.ID90H, 0, buffer, 0, 2);

        //    // Read AB
        //    memset(buffer, 0x00, 4);
        //    buffer[0] = 0xAB;
        //    SPIWrite(0, 0, 4, buffer);
        //    result = SPIRead(1, 0, 1, ref buffer);
        //    memcpy(id.IDABH, 0, buffer, 0, 1);

        //    // Read 15
        //    buffer[0] = 0x15;
        //    SPIWrite(0, 0, 1, buffer);
        //    memset(buffer, 0xFF, 4);
        //    result = SPIRead(1, 0, 2, ref buffer);
        //    memcpy(id.ID15H, 0, buffer, 0, 2);

        //    return id;
        //}

        public static byte[] ReadSPIChip(int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            byte[] result = null;

            if (ConnectedProgrammer == 1)
            {
                result = ReadSPIChip341(chipSize, pageSize, spiCommand, otp, pb, label);
            }
            else if (ConnectedProgrammer == 7)
            {
                result = ReadSPIChip347(chipSize, pageSize, spiCommand, otp, pb, label);
            }

            return result;
        }
        public static byte[] ReadSPIChip341(int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            byte[] result = null;

            IsRunning = true;
            CH341DLL.CH341OpenDevice(0);

            StartSpiMode25();

            switch (spiCommand)
            {
                case "25":
                    result = ReadDataSPI25(chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
                case "45":
                    result = ReadDataSPI45(chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
                case "95":
                    result = ReadDataSPI95(chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
            }

            StopSpiMode25();

            CH341DLL.CH341CloseDevice(0);
            IsRunning = false;

            label.Text = "Reading finished.";

            return result;
        }

        public static byte[] ReadSPIChip347(int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            byte[] result = null;

            IsRunning = true;
            CH347DLL.CH347OpenDevice(0);

            if (!CH347Init())
                return null;

            switch (spiCommand)
            {
                case "25":
                    result = ReadDataSPI25(chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
                case "45":
                    result = ReadDataSPI45(chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
                case "95":
                    result = ReadDataSPI95(chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
            }

            CH347DLL.CH347CloseDevice(0);
            IsRunning = false;

            label.Text = "Reading finished.";

            return result;
        }

        public static bool CH347Init()
        {
            SPI_CONFIG cfg = new SPI_CONFIG() { iMode = 3, iClock = SPI_Speed, iByteOrder = 1, iSpiWriteReadInterval = 0, iSpiOutDefaultData = 0xFF, iChipSelect = 0, CS1Polarity = 0, CS2Polarity = 0, iIsAutoDeativeCS = 0, iActiveDelay = 0, iDelayDeactive = 0 };

            bool result = CH347DLL.CH347SPI_Init(0, ref cfg);

            //CH347DLL.CH347SPI_SetChipSelect(0, 1, 0, 0, 0, 0);

            return result;
        }

        public static byte[] ReadDataSPI25(int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            MemoryStream ms = new MemoryStream();

            int FLASH_SIZE_128BIT = 16777216;
            int bytesRead = 0;
            int address = 0;

            int iPageSize = pageSize == "SSTB" || pageSize == "SSTW" ? 2048 : int.Parse(pageSize);

            byte[] buffer = new byte[iPageSize];

            int bufferSize = buffer.Length;
            if (bufferSize > chipSize)
                bufferSize = chipSize;

            if (pb != null)
            {
                pb.Maximum = chipSize / iPageSize;
                pb.Value = 0;
            }

            if (chipSize > FLASH_SIZE_128BIT)
                Enable4BitMode();

            while (address < chipSize)
            {
                if (iPageSize > chipSize - address)
                    iPageSize = chipSize - address;

                if (chipSize > FLASH_SIZE_128BIT)
                    bytesRead = bytesRead + Read32BitAddressSPI25(address, iPageSize, ref buffer);
                else
                    bytesRead = bytesRead + ReadSPI25(address, iPageSize, ref buffer);

                ms.Write(buffer, 0, iPageSize);

                address += iPageSize;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                        label.Text = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }
            }

            if (chipSize > FLASH_SIZE_128BIT)
                Disable4BitMode();

            byte[] result = ms.ToArray();
            ms.Close();
            ms.Dispose();

            return result;
        }

        public static int Read32BitAddressSPI25(int address, int pageSize, ref byte[] buffer)
        {
            byte[] status = new byte[5];

            status[0] = READ_DATA;
            status[1] = (byte)((address & 0xFF000000) >> 24);
            status[2] = (byte)((address & 0x00FF0000) >> 16);
            status[3] = (byte)((address & 0x0000FF00) >> 8);
            status[4] = (byte)(address & 0x000000FF);

            SPIWrite(0, 0, 5, status);

            return SPIRead(1, 0, pageSize, ref buffer);
        }

        public static int ReadSPI25(int address, int pageSize, ref byte[] buffer)
        {
            byte[] status = new byte[4];

            status[0] = READ_DATA;
            status[1] = (byte)((address & 0xFF0000) >> 16);
            status[2] = (byte)((address & 0x00FF00) >> 8);
            status[3] = (byte)(address & 0x0000FF);

            SPIWrite(0, 0, 4, status);

            return SPIRead(1, 0, pageSize, ref buffer);
        }

        public static void Enable4BitMode()
        {
            SPIWrite(1, 0, 1, new byte[] { 0xB7 });
        }

        public static void Disable4BitMode()
        {
            SPIWrite(1, 0, 1, new byte[] { 0xE9 });
        }

        public static void EnableWrite()
        {
            SPIWrite(1, 0, 1, new byte[] { 0x06 });
        }

        public static void DisableWrite()
        {
            SPIWrite(1, 0, 1, new byte[] { 0x04 });
        }

        public static byte[] ReadDataSPI45(int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            MemoryStream ms = new MemoryStream();

            int bytesRead = 0;
            int address = 0;

            int iPageSize = pageSize == "SSTB" || pageSize == "SSTW" ? 2048 : int.Parse(pageSize);

            byte[] buffer = new byte[iPageSize];

            int bufferSize = buffer.Length;
            if (bufferSize > chipSize)
                bufferSize = chipSize;

            if (pb != null)
            {
                pb.Maximum = chipSize / iPageSize;
                pb.Value = 0;
            }

            while (address < chipSize)
            {
                if (iPageSize > chipSize - address)
                    iPageSize = chipSize - address;

                bytesRead = bytesRead + ReadSPI45(address, iPageSize, ref buffer);

                ms.Write(buffer, 0, iPageSize);

                address += iPageSize;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                        label.Text = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }

            }

            byte[] result = ms.ToArray();
            ms.Close();
            ms.Dispose();

            return result;
        }

        public static int ReadSPI45(int address, int pageSize, ref byte[] buffer)
        {
            byte[] status = new byte[4];

            status[0] = 0xE8; // Legacy command
            status[1] = (byte)((address & 0xFF0000) >> 16);
            status[2] = (byte)((address & 0x00FF00) >> 8);
            status[3] = 0x00;

            SPIWrite(0, 0, 4, status);

            return SPIRead(1, 0, pageSize, ref buffer);
        }

        public static byte[] ReadDataSPI95(int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            MemoryStream ms = new MemoryStream();

            int bytesRead = 0;
            int address = 0;

            int iPageSize = pageSize == "SSTB" || pageSize == "SSTW" ? 2048 : int.Parse(pageSize);

            byte[] buffer = new byte[iPageSize];

            int bufferSize = buffer.Length;
            if (bufferSize > chipSize)
                bufferSize = chipSize;

            if (pb != null)
            {
                pb.Maximum = chipSize / iPageSize;
                pb.Value = 0;
            }

            while (address < chipSize)
            {
                if (iPageSize > chipSize - address)
                    iPageSize = chipSize - address;

                bytesRead = bytesRead + ReadSPI95(address, iPageSize, chipSize, ref buffer);

                ms.Write(buffer, 0, iPageSize);

                address += iPageSize;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                        label.Text = "Reading blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }
            }

            byte[] result = ms.ToArray();
            ms.Close();
            ms.Dispose();

            return result;
        }

        public static int ReadSPI95(int address, int pageSize, int chipSize, ref byte[] buffer)
        {
            byte[] status = new byte[4];
            status[0] = READ_DATA;
            int bufferLen = 0;

            if (chipSize < 512)
            {
                status[1] = (byte)address;
                bufferLen = 2;
            }
            else if (chipSize == 512)
            {
                if (address < 255)
                    status[1] = (byte)address;
                else
                    status[1] = (byte)(address - 256);
                bufferLen = 2;
            }
            else if (chipSize > 512 && chipSize <= 65536)
            {
                status[1] = (byte)((address & 0xFF00) >> 8);
                status[2] = (byte)(address & 0x00FF);
                bufferLen = 3;
            }
            else if (chipSize > 65536)
            {
                status[1] = (byte)((address & 0xFF0000) >> 16);
                status[2] = (byte)((address & 0x00FF00) >> 8);
                status[3] = (byte)(address & 0x0000FF);
                bufferLen = 4;
            }

            SPIWrite(0, 0, bufferLen, status);

            return SPIRead(1, 0, pageSize, ref buffer);
        }

        public static void WriteSPIChip(Stream stream, int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            IsRunning = true;
            if (ConnectedProgrammer == 1)
            {
                CH341DLL.CH341OpenDevice(0);
                StartSpiMode25();
                CH341DLL.CH341SetDelaymS(0, 50);
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347OpenDevice(0);

                if (!CH347Init())
                    return;
            }

            stream.Position = 0;

            switch (spiCommand)
            {
                case "25":
                    WriteDataSPI25(stream, chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
                case "45":
                    WriteDataSPI45(stream, chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
                case "95":
                    WriteDataSPI95(stream, chipSize, pageSize, spiCommand, otp, pb, label);
                    break;
            }

            if (ConnectedProgrammer == 1)
            {
                StopSpiMode25();

                CH341DLL.CH341CloseDevice(0);
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347CloseDevice(0);
            }

            IsRunning = false;

            label.Text = "Writing finished.";
        }

        public static void WriteDataSPI25(Stream stream, int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            int FLASH_SIZE_128BIT = 16777216;
            int bytesWrite = 0;
            int address = 0;

            int iPageSize = pageSize == "SSTB" || pageSize == "SSTW" ? 2048 : int.Parse(pageSize);

            byte[] buffer = new byte[iPageSize];

            int streamSize = (int)stream.Length;

            if (pb != null)
            {
                //pb.Maximum = chipSize / iPageSize;
                pb.Maximum = streamSize / iPageSize;
                if (pb.Maximum == 0)
                    pb.Maximum = 1;
                pb.Value = 0;
            }

            if (chipSize > FLASH_SIZE_128BIT)
                Enable4BitMode();

            while (address < streamSize)
            {
                if ((((pageSize == "SSTB") || (pageSize == "SSTB")) && (address == 0)) || (int.TryParse(pageSize, out int r)))
                    EnableWrite();

                //if (chipSize - address < iPageSize)
                //    iPageSize = chipSize - address;
                if (streamSize - address < iPageSize)
                    iPageSize = streamSize - address;

                stream.Read(buffer, 0, iPageSize);

                //if (iPageSize < buffer.Length)
                //{
                //   for (int bi = iPageSize; bi < buffer.Length; ++bi)
                //        buffer[bi] = 0xFF;
                //}

                if (pageSize == "SSTB")
                {
                    if (address == 0)
                    {
                        bytesWrite = bytesWrite + WriteSPI25(0xAF, address, iPageSize, buffer);
                    }
                    else
                    {
                        bytesWrite = bytesWrite + WriteSPISSTB(0xAF, buffer[0]);
                    }
                }
                else if (pageSize == "SSTB")
                {
                    if (address == 0)
                    {
                        bytesWrite = bytesWrite + WriteSPI25(0xAD, address, iPageSize, buffer);
                    }
                    else
                    {
                        bytesWrite = bytesWrite + WriteSPISSTW(0xAD, buffer[0], buffer[1]);
                    }
                }
                else
                {
                    if (chipSize > FLASH_SIZE_128BIT)
                        bytesWrite = bytesWrite + Write32BitAddressSPI25(0x02, address, iPageSize, buffer);
                    else
                        bytesWrite = bytesWrite + WriteSPI25(0x02, address, iPageSize, buffer);
                }

                while (BusySPI25())
                {
                    Application.DoEvents();
                    //Thread.Sleep(10);
                }

                address += iPageSize;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                        label.Text = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }

            }

            if (chipSize > FLASH_SIZE_128BIT)
                Disable4BitMode();

            DisableWrite();
        }

        public static int Erase4KSPI25(byte operationCode, int address)
        {
            EnableWrite();

            byte[] status = new byte[4];

            status[0] = operationCode;
            status[1] = (byte)((address & 0xFF0000) >> 16);
            status[2] = (byte)((address & 0x00FF00) >> 8);
            status[3] = (byte)(address & 0x0000FF);

            int result = SPIWrite(1, 0, 4, status);

            DisableWrite();

            if (ConnectedProgrammer == 1)
                CH341DLL.CH341SetDelaymS(0, 2);

            return result;
        }

        public static int WriteSPI25(byte operationCode, int address, int bufferLen, byte[] buffer)
        {
            byte[] status = new byte[4];

            status[0] = operationCode;
            status[1] = (byte)((address & 0xFF0000) >> 16);
            status[2] = (byte)((address & 0x00FF00) >> 8);
            status[3] = (byte)(address & 0x0000FF);

            SPIWrite(0, 0, 4, status);

            int result = SPIWrite(1, 0, bufferLen, buffer);

            if (ConnectedProgrammer == 1)
                CH341DLL.CH341SetDelaymS(0, 2);

            return result;
        }

        public static int Erase4K32BitAddressSPI25(byte operationCode, int address)
        {
            byte[] status = new byte[5];

            status[0] = operationCode;
            status[1] = (byte)((address & 0xFF000000) >> 24);
            status[2] = (byte)((address & 0x00FF0000) >> 16);
            status[3] = (byte)((address & 0x0000FF00) >> 8);
            status[4] = (byte)(address & 0x000000FF);

            int result = SPIWrite(1, 0, 5, status);

            if (ConnectedProgrammer == 1)
                CH341DLL.CH341SetDelaymS(0, 2);

            return result;
        }

        public static int Write32BitAddressSPI25(byte operationCode, int address, int bufferLen, byte[] buffer)
        {
            byte[] status = new byte[5];

            status[0] = operationCode;
            status[1] = (byte)((address & 0xFF000000) >> 24);
            status[2] = (byte)((address & 0x00FF0000) >> 16);
            status[3] = (byte)((address & 0x0000FF00) >> 8);
            status[4] = (byte)(address & 0x000000FF);

            SPIWrite(0, 0, 5, status);

            int result = SPIWrite(1, 0, bufferLen, buffer);

            if (ConnectedProgrammer == 1)
                CH341DLL.CH341SetDelaymS(0, 2);

            return result;
        }

        public static int WriteSPISSTB(byte operationCode, byte data)
        {
            EnableWrite();
            return SPIWrite(1, 0, 2, new byte[] { operationCode, data }) - 1;
        }

        public static int WriteSPISSTW(byte operationCode, byte data1, byte data2)
        {
            EnableWrite();
            return SPIWrite(1, 0, 3, new byte[] { operationCode, data1, data2 }) - 1;
        }

        public static bool BusySPI25()
        {
            byte[] reg = new byte[] { 0xFF };
            ReadRegisterSPI25(ref reg);

            BitArray ba = new BitArray(reg);
            bool result = ba[0];

            return result;
        }

        public static void WriteRegisterSPI25(byte register, byte operationCode = 0x01)
        {
            byte[] buffer = new byte[2];

            SPIWrite(1, 0, 1, new byte[] { 0x50 });

            buffer[0] = operationCode;
            buffer[1] = register;

            SPIWrite(1, 0, 2, buffer);
        }

        public static void WriteRegisterSPI25(byte register1, byte register2, byte operationCode = 0x01)
        {
            byte[] buffer = new byte[2];

            SPIWrite(1, 0, 1, new byte[] { 0x50 });

            buffer[0] = operationCode;
            buffer[1] = register1;
            buffer[2] = register2;

            SPIWrite(1, 0, 3, buffer);
        }

        public static int ReadRegisterSPI25(ref byte[] register, byte operationCode = 0x05)
        {
            SPIWrite(0, 0, 1, new byte[] { operationCode });
            return SPIRead(1, 0, 1, ref register);
        }

        public static void WriteDataSPI45(Stream stream, int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            int bytesWrite = 0;
            int address = 0;

            int iPageSize = int.Parse(pageSize);

            byte[] buffer = new byte[iPageSize];

            if (pb != null)
            {
                pb.Maximum = chipSize / iPageSize;
                pb.Value = 0;
            }

            while (address < chipSize / iPageSize)
            {
                stream.Read(buffer, 0, iPageSize);

                bytesWrite = bytesWrite + WriteSPI45(address, iPageSize, buffer);

                while (BusySPI45())
                {
                    Application.DoEvents();
                    //Thread.Sleep(10);
                }

                address += 1;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                        label.Text = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }
            }

        }

        public static int WriteSPI45(int address, int pageSize, byte[] buffer)
        {
            byte[] status = new byte[4];

            status[0] = 0x82; // Legacy command
            status[1] = (byte)((address & 0xFF0000) >> 16);
            status[2] = (byte)((address & 0x00FF00) >> 8);
            status[3] = 0x00;

            SPIWrite(0, 0, 4, status);

            int result = SPIWrite(1, 0, pageSize, buffer);

            CH341DLL.CH341SetDelaymS(0, 2);

            return result;
        }

        public static bool BusySPI45()
        {
            byte[] reg = new byte[] { 0x00 };
            ReadRegisterSPI45(ref reg);

            BitArray ba = new BitArray(reg);
            bool result = ba[7];

            return result;
        }

        public static int ReadRegisterSPI45(ref byte[] register, byte operationCode = 0xD7)
        {
            SPIWrite(0, 0, 1, new byte[] { operationCode });
            return SPIRead(1, 0, 1, ref register);
        }

        public static void WriteDataSPI95(Stream stream, int chipSize, string pageSize, string spiCommand, int otp, ProgressBar pb, ToolStripStatusLabel label)
        {
            int bytesWrite = 0;
            int address = 0;

            int iPageSize = int.Parse(pageSize);

            byte[] buffer = new byte[iPageSize];

            if (pb != null)
            {
                pb.Maximum = chipSize / iPageSize;
                pb.Value = 0;
            }



            while (address < chipSize)
            {
                EnableWrite();

                if (chipSize - address < iPageSize)
                    iPageSize = chipSize - address;

                stream.Read(buffer, 0, iPageSize);

                bytesWrite = bytesWrite + WriteSPI95(address, iPageSize, chipSize, buffer);

                while (BusySPI25())
                {
                    Application.DoEvents();
                    //Thread.Sleep(10);
                }

                address += iPageSize;

                if (pb != null)
                {
                    if (UpdateStatus)
                    {
                        //string str = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        //UpdateLabel(label.GetCurrentParent(), label, str);
                        pb.Value += 1;
                        label.Text = "Writing blocks (" + pb.Value + " of " + pb.Maximum + ")" + " Time elapsed: " + GetElapsedTime(Start, DateTime.Now);
                        Application.DoEvents();
                    }
                    else
                    {
                        int val = pb.Value + 1;
                        UpdateProgress(pb, val);
                    }
                }
            }

            DisableWrite();
        }

        public static int WriteSPI95(int address, int pageSize, int chipSize, byte[] buffer)
        {

            byte[] status = new byte[4];

            int bufferLen = 0;

            if (chipSize < 512)
            {
                status[0] = 0x02;
                status[1] = (byte)address;
                bufferLen = 2;
            }
            else if (chipSize == 512)
            {
                if (address < 255)
                {
                    status[0] = 0x02;
                    status[1] = (byte)address;
                }
                else
                {
                    status[0] = 0x0A;
                    status[1] = (byte)(address - 256);
                }
                bufferLen = 2;
            }
            else if (chipSize > 512 && chipSize <= 65536)
            {
                status[0] = 0x02;
                status[1] = (byte)((address & 0xFF00) >> 8);
                status[2] = (byte)(address & 0x00FF);
                bufferLen = 3;
            }
            else if (chipSize > 65536)
            {
                status[0] = 0x02;
                status[1] = (byte)((address & 0xFF0000) >> 16);
                status[2] = (byte)((address & 0x00FF00) >> 8);
                status[3] = (byte)(address & 0x0000FF);
                bufferLen = 4;
            }

            SPIWrite(0, 0, bufferLen, status);

            int result = SPIWrite(1, 0, pageSize, buffer);

            if (ConnectedProgrammer == 1)
                CH341DLL.CH341SetDelaymS(0, 2);

            return result;
        }

        public static int SPIWrite(int bufferLen, byte[] buffer)
        {
            int result = -1;

            if (ConnectedProgrammer == 1)
            {
                result = SPIWriteCH341(bufferLen, buffer);
            }
            else if (ConnectedProgrammer == 7)
            {
                result = SPIWriteCH347(bufferLen, buffer);
            }

            return result;
        }
        public static int SPIWriteCH341(int bufferLen, byte[] buffer)
        {
            int result = 0;

            if (!CH341DLL.CH341StreamSPI4(0, 0, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            return result;
        }

        public static int SPIWriteCH347(int bufferLen, byte[] buffer)
        {
            int result = 0;

            if (!CH347DLL.CH347StreamSPI4(0, 0, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            return result;
        }

        public static int SPIRead(int bufferLen, ref byte[] buffer)
        {
            int result = -1;

            if (ConnectedProgrammer == 1)
            {
                result = SPIReadCH341(bufferLen, ref buffer);
            }
            else if (ConnectedProgrammer == 7)
            {
                result = SPIReadCH347(bufferLen, ref buffer);
            }

            return result;
        }
        public static int SPIReadCH341(int bufferLen, ref byte[] buffer)
        {
            int result = 0;

            if (!CH341DLL.CH341StreamSPI4(0, 0, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            return result;
        }

        public static int SPIReadCH347(int bufferLen, ref byte[] buffer)
        {
            int result = 0;

            if (!CH347DLL.CH347StreamSPI4(0, 0, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            return result;
        }

        public static int SPIWrite(int value, int index, int bufferLen, byte[] buffer)
        {
            int result = -1;

            if (ConnectedProgrammer == 1)
            {
                result = SPIWrite341(value, index, bufferLen, buffer);
            }
            else if (ConnectedProgrammer == 7)
            {
                result = SPIWrite347(value, index, bufferLen, buffer);
            }

            return result;
        }
        public static int SPIWrite341(int value, int index, int bufferLen, byte[] buffer)
        {
            int result = 0;

            CH341DLL.CH341Set_D5_D0(0, 0x29, 0);

            if (!CH341DLL.CH341StreamSPI4(0, 0, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            if (value == 1)
                CH341DLL.CH341Set_D5_D0(0, 0x29, 1);

            return result;
        }

        public static int SPIWrite347(int value, int index, int bufferLen, byte[] buffer)
        {
            int result = 0;

            CH347DLL.CH347SPI_SetChipSelect(0, 1, 0, 0, 0, 0);

            if (!CH347DLL.CH347StreamSPI4(0, 0, (uint)bufferLen, buffer))
                //if (!CH347DLL.CH347SPI_Write(0, 0x80, (uint)bufferLen, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            if (value == 1)
                CH347DLL.CH347SPI_SetChipSelect(0, 1, 1, 0, 0, 0);

            return result;
        }

        public static int SPIRead(int value, int index, int bufferLen, ref byte[] buffer)
        {
            int result = -1;

            if (ConnectedProgrammer == 1)
            {
                result = SPIRead341(value, index, bufferLen, ref buffer);
            }
            else if (ConnectedProgrammer == 7)
            {
                result = SPIRead347(value, index, bufferLen, ref buffer);
            }

            return result;
        }
        public static int SPIRead341(int value, int index, int bufferLen, ref byte[] buffer)
        {
            int result = 0;

            CH341DLL.CH341Set_D5_D0(0, 0x29, 0);

            if (!CH341DLL.CH341StreamSPI4(0, 0, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            if (value == 1)
                CH341DLL.CH341Set_D5_D0(0, 0x29, 1);

            return result;
        }

        public static int SPIRead347(int value, int index, int bufferLen, ref byte[] buffer)
        {
            int result = 0;

            CH347DLL.CH347SPI_SetChipSelect(0, 1, 0, 0, 0, 0);

            if (!CH347DLL.CH347StreamSPI4(0, 0, (uint)bufferLen, buffer))
                //if (!CH347DLL.CH347SPI_WriteRead(0, 0x80, (uint)bufferLen, buffer))
                //if (!CH347DLL.CH347SPI_Read(0, 0x80, (uint)bufferLen, (uint)bufferLen, buffer))
                result = 0;
            else
                result = bufferLen;

            if (value == 1)
                CH347DLL.CH347SPI_SetChipSelect(0, 1, 1, 0, 0, 0);

            return result;
        }

        public static void EraseSPIChip25(ToolStripStatusLabel label)
        {
            IsRunning = true;

            if (ConnectedProgrammer == 1)
            {
                CH341DLL.CH341OpenDevice(0);

                StartSpiMode25();
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347OpenDevice(0);
                if (!CH347Init())
                    return;

            }

            EnableWrite();

            SPIWrite(1, 0, 1, new byte[] { 0x62 }); // ATMEL
            SPIWrite(1, 0, 1, new byte[] { 0x60 }); // SST
            SPIWrite(1, 0, 1, new byte[] { 0xC7 }); // STANDARD

            while (BusySPI25())
            {
                //label.Text = "Chip earsing in progress.";
                //Application.DoEvents();
                string str = "Chip earsing in progress.";
                UpdateLabel(label.GetCurrentParent(), label, str);
            }

            DisableWrite();

            if (ConnectedProgrammer == 1)
            {
                StopSpiMode25();

                CH341DLL.CH341CloseDevice(0);
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347CloseDevice(0);
            }

            IsRunning = false;

            label.Text = "Chip is earsed successfully.";
        }

        public static void EraseSPIChip45(ToolStripStatusLabel label)
        {
            IsRunning = true;
            if (ConnectedProgrammer == 1)
            {
                CH341DLL.CH341OpenDevice(0);
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347OpenDevice(0);
                if (!CH347Init())
                    return;
            }

            SPIWrite(1, 0, 4, new byte[] { 0xC7, 0x94, 0x80, 0x9A });

            while (BusySPI45())
            {
                //label.Text = "Chip earsing in progress.";
                //Application.DoEvents();
                string str = "Chip earsing in progress.";
                UpdateLabel(label.GetCurrentParent(), label, str);
            }

            if (ConnectedProgrammer == 1)
            {
                CH341DLL.CH341CloseDevice(0);
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347CloseDevice(0);
            }

            IsRunning = false;

            label.Text = "Chip is earsed successfully.";
        }

        public static string GetElapsedTime(DateTime from, DateTime to)
        {
            string result = "";

            TimeSpan diff = to.Subtract(from);
            result = String.Format("{0,2:D2}:{1,2:D2}:{2,2:D2}", diff.Hours, diff.Minutes, diff.Seconds);

            return result;
        }

        public static void LockSPIChip25(ToolStripStatusLabel label)
        {
            IsRunning = true;

            if (ConnectedProgrammer == 1)
            {
                CH341DLL.CH341OpenDevice(0);

                StartSpiMode25();
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347OpenDevice(0);
                if (!CH347Init())
                    return;

            }

            //byte[] reg1 = new byte[] { 0xFF };
            //byte[] reg2 = new byte[] { 0xFF };
            //byte[] reg3 = new byte[] { 0xFF };
            //ReadRegisterSPI25(ref reg1, 0x05);
            //ReadRegisterSPI25(ref reg2, 0x35);
            //ReadRegisterSPI25(ref reg3, 0x15);

            //BitArray ba = new BitArray(reg);
            //bool result = ba[0];

            byte[] reg3 = new byte[] { 0xFF };
            ReadRegisterSPI25(ref reg3, 0x15);

            BitArray ba = new BitArray(reg3);
            ba[2] = true;
            ba.CopyTo(reg3, 0);

            EnableWrite();

            WriteRegisterSPI25(reg3[0], 0x11);

            SPIWrite(1, 0, 1, new byte[] { 0x7E }); // STANDARD

            while (BusySPI25())
            {
                //label.Text = "Chip locking in progress.";
                //Application.DoEvents();
                string str = "Chip locking in progress.";
                UpdateLabel(label.GetCurrentParent(), label, str);
            }

            DisableWrite();

            if (ConnectedProgrammer == 1)
            {
                StopSpiMode25();

                CH341DLL.CH341CloseDevice(0);
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347CloseDevice(0);
            }

            IsRunning = false;

            label.Text = "Chip is locked successfully.";
        }

        public static void UnlockSPIChip25(ToolStripStatusLabel label)
        {
            IsRunning = true;

            if (ConnectedProgrammer == 1)
            {
                CH341DLL.CH341OpenDevice(0);

                StartSpiMode25();
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347OpenDevice(0);
                if (!CH347Init())
                    return;

            }

            EnableWrite();

            SPIWrite(1, 0, 1, new byte[] { 0x98 }); // STANDARD

            while (BusySPI25())
            {
                //label.Text = "Chip unlocking in progress.";
                //Application.DoEvents();
                string str = "Chip unlocking in progress.";
                UpdateLabel(label.GetCurrentParent(), label, str);
            }

            DisableWrite();

            if (ConnectedProgrammer == 1)
            {
                StopSpiMode25();

                CH341DLL.CH341CloseDevice(0);
            }
            else if (ConnectedProgrammer == 7)
            {
                CH347DLL.CH347CloseDevice(0);
            }

            IsRunning = false;

            label.Text = "Chip is unlocked successfully.";
        }

        private static void UpdateProgress(ProgressBar pb, int value)
        {
            if (pb.InvokeRequired)                            // If invoke is required
            {
                SetProgressCallback cb = new SetProgressCallback(UpdateProgress);   // Initialise the delegate to enable cross thread communication
                pb.Invoke(cb, new object[] { pb, value });        // Invoke the delegate and pass the value across
            }
            else                                                   // No invoke is required
            {
                pb.Value = value;
            }
        }
        private static void UpdateLabel(ToolStrip ts, ToolStripLabel label, string text)
        {
            //if (label.GetCurrentParent().InvokeRequired)
            if (ts.InvokeRequired)
            {
                SetLabelCallback cb = new SetLabelCallback(UpdateLabel);   // Initialise the delegate to enable cross thread communication
                label.GetCurrentParent().Invoke(cb, new object[] { ts, label, text });        // Invoke the delegate and pass the value across
            }
            else
            {
                label.Text = text;
                ts.Update();
            }
        }
    }
}
