using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using static CH341A_Programmer.CH341DLL;
using static CH341A_Programmer.CH347DLL;
using System.Runtime.InteropServices.ComTypes;

namespace CH341A_Programmer
{
    /*
    public struct SPI_CONFIG
    {                                        // USB控制传输的建立阶段的数据请求包结构
        public byte iMode;                   // 0-3:SPI Mode0/1/2/3
        public byte iClock;                  // 0=60MHz, 1=30MHz, 2=15MHz, 3=7.5MHz, 4=3.75MHz, 5=1.875MHz, 6=937.5KHz，7=468.75KHz
        public byte iByteOrder;              // 0=低位在前(LSB), 1=高位在前(MSB)
        public UInt16 iSpiWriteReadInterval; // SPI接口常规读取写入数据命令，单位为uS
        public byte iSpiOutDefaultData;      // SPI读数据时默认输出数据
        public UInt32 iChipSelect;           // 片选控制, 位7为0则忽略片选控制, 位7为1则参数有效: 位1位0为00/01分别选择CS1/CS2引脚作为低电平有效片选
        public byte CS1Polarity;             // 位0：片选CS1极性控制：0：低电平有效；1：高电平有效；
        public byte CS2Polarity;             // 位0：片选CS2极性控制：0：低电平有效；1：高电平有效；
        public UInt16 iIsAutoDeativeCS;      // 操作完成后是否自动撤消片选
        public UInt16 iActiveDelay;          // 设置片选后执行读写操作的延时时间,单位us
        public UInt32 iDelayDeactive;        // 撤消片选后执行读写操作的延时时间,单位us
    }

    
    public struct DEV_INFOR
    {                                        // USB控制传输的建立阶段的数据请求包结构
        public byte iIndex;                  // 当前打开序号
        public byte[] DevicePath;            // 设备链接名,用于CreateFile
        public byte UsbClass;                // 驱动类别 0:CH347_USB_CH341, 2:CH347_USB_HID,3:CH347_USB_VCP
        public byte FuncType;                // 功能类别 0:CH347_FUNC_UART,1:CH347_FUNC_SPI_I2C,2:CH347_FUNC_JTAG_I2C
        public byte[] DeviceID;              // USB\VID_xxxx&PID_xxxx
        public byte ChipMode;                // 芯片工作模式,0:Mode0(UART0/1); 1:Mode1(Uart1+SPI+I2C); 2:Mode2(HID Uart1+SPI+I2C) 3:Mode3(Uart1+Jtag+IIC) 4:CH347F(Uart*2+Jtag/SPI/IIC)
        public IntPtr DevHandle;             // 设备句柄
        public UInt16 BulkOutEndpMaxSize;    // 批量上传端点大小
        public UInt16 BulkInEndpMaxSize;     // 批量下传端点大小
        public byte UsbSpeedType;            // USB速度类型，0:FS,1:HS,2:SS
        public byte CH347IfNum;              // USB接口号: CH347T: IF0:UART;   IF1:SPI/IIC/JTAG/GPIO
                                             //           CH347F: IF0:UART0;  IF1:UART1; IF 2:SPI/IIC/JTAG/GPIO
        public byte DataUpEndp;              // 批量上传端点地址
        public byte DataDnEndp;              // 批量下传端点地址
        public byte[] ProductString;         // USB产品字符串
        public byte[] ManufacturerString;    // USB厂商字符串
        public UInt32 WriteTimeout;          // USB写超时
        public UInt32 ReadTimeout;           // USB读超时
        public byte[] FuncDescStr;           // 接口功能描述符
        public byte FirewareVer;             // 固件版本,十六进制值
    }
    */

    [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Ansi)]
    public struct SPI_CONFIG
    {                                        // USB控制传输的建立阶段的数据请求包结构
        [FieldOffset(0)]
        public byte iMode;                   // 0-3:SPI Mode0/1/2/3
        [FieldOffset(1)]
        public byte iClock;                  // 0=60MHz, 1=30MHz, 2=15MHz, 3=7.5MHz, 4=3.75MHz, 5=1.875MHz, 6=937.5KHz，7=468.75KHz
        [FieldOffset(2)]
        public byte iByteOrder;              // 0=低位在前(LSB), 1=高位在前(MSB)
        [FieldOffset(3)]
        public UInt16 iSpiWriteReadInterval; // SPI接口常规读取写入数据命令，单位为uS
        [FieldOffset(5)]
        public byte iSpiOutDefaultData;      // SPI读数据时默认输出数据
        [FieldOffset(6)]
        public UInt32 iChipSelect;           // 片选控制, 位7为0则忽略片选控制, 位7为1则参数有效: 位1位0为00/01分别选择CS1/CS2引脚作为低电平有效片选
        [FieldOffset(10)]
        public byte CS1Polarity;             // 位0：片选CS1极性控制：0：低电平有效；1：高电平有效；
        [FieldOffset(11)]
        public byte CS2Polarity;             // 位0：片选CS2极性控制：0：低电平有效；1：高电平有效；
        [FieldOffset(12)]
        public UInt16 iIsAutoDeativeCS;      // 操作完成后是否自动撤消片选
        [FieldOffset(14)]
        public UInt16 iActiveDelay;          // 设置片选后执行读写操作的延时时间,单位us
        [FieldOffset(16)]
        public UInt32 iDelayDeactive;        // 撤消片选后执行读写操作的延时时间,单位us
    }


    [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Ansi)]
    public struct DEV_INFOR
    {                                        // USB控制传输的建立阶段的数据请求包结构
        [FieldOffset(0)]
        public byte iIndex;                  // 当前打开序号
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64), FieldOffset(16)]
        public byte[] DevicePath;            // 设备链接名,用于CreateFile
        [FieldOffset(18)]
        public byte UsbClass;                // 驱动类别 0:CH347_USB_CH341, 2:CH347_USB_HID,3:CH347_USB_VCP
        [FieldOffset(19)]
        public byte FuncType;                // 功能类别 0:CH347_FUNC_UART,1:CH347_FUNC_SPI_I2C,2:CH347_FUNC_JTAG_I2C
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64), FieldOffset(35)]
        public byte[] DeviceID;              // USB\VID_xxxx&PID_xxxx
        [FieldOffset(36)]
        public byte ChipMode;                // 芯片工作模式,0:Mode0(UART0/1); 1:Mode1(Uart1+SPI+I2C); 2:Mode2(HID Uart1+SPI+I2C) 3:Mode3(Uart1+Jtag+IIC) 4:CH347F(Uart*2+Jtag/SPI/IIC)
        [FieldOffset(0)]
        public IntPtr DevHandle;             // 设备句柄
        [FieldOffset(0)]
        public UInt16 BulkOutEndpMaxSize;    // 批量上传端点大小
        [FieldOffset(2)]
        public UInt16 BulkInEndpMaxSize;     // 批量下传端点大小
        [FieldOffset(37)]
        public byte UsbSpeedType;            // USB速度类型，0:FS,1:HS,2:SS
        [FieldOffset(38)]
        public byte CH347IfNum;              // USB接口号: CH347T: IF0:UART;   IF1:SPI/IIC/JTAG/GPIO
                                             //           CH347F: IF0:UART0;  IF1:UART1; IF 2:SPI/IIC/JTAG/GPIO
        [FieldOffset(39)]
        public byte DataUpEndp;              // 批量上传端点地址
        [FieldOffset(40)]
        public byte DataDnEndp;              // 批量下传端点地址
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64), FieldOffset(56)]
        public byte[] ProductString;         // USB产品字符串
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64), FieldOffset(72)]
        public byte[] ManufacturerString;    // USB厂商字符串
        [FieldOffset(0)]
        public UInt32 WriteTimeout;          // USB写超时
        [FieldOffset(4)]
        public UInt32 ReadTimeout;           // USB读超时
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64), FieldOffset(88)]
        public byte[] FuncDescStr;           // 接口功能描述符
        [FieldOffset(89)]
        public byte FirewareVer;             // 固件版本,十六进制值
    }

    public class CH347DLL
    {
        public const int mCH341_MAX_NUMBER = 32;			// 最多同时连接的CH341数

        public const int mMAX_BUFFER_LENGTH = 0x1000;       // 数据缓冲区最大长度4096

        public const int mDEFAULT_BUFFER_LEN = 0x0400;      // 数据缓冲区默认长度1024

        // CH341端点地址
        public const int mCH341_ENDP_DATA_UP = 0x86;		// CH341的数据块上传端点的地址
        public const int mCH341_ENDP_DATA_DOWN = 0x06;		// CH341的数据块下传端点的地址


        // 设备层接口提供的管道操作命令
        public const int mPipeDeviceCtrl = 0x00000004;	// CH341的综合控制管道
        public const int mPipeDataUp = 0x00000006;	// CH341的数据块上传管道
        public const int mPipeDataDown = 0x00000007;	// CH341的数据块下传管道

        // 应用层接口的功能代码
        public const int mFuncNoOperation = 0x00000000;	// 无操作
        public const int mFuncGetVersion = 0x00000001;	// 获取驱动程序版本号
        public const int mFuncGetConfig = 0x00000002;	// 获取USB设备配置描述符
        public const int mFuncSetTimeout = 0x00000009;	// 设置USB通讯超时
        public const int mFuncSetExclusive = 0x0000000b;	// 设置独占使用
        public const int mFuncResetDevice = 0x0000000c;	// 复位USB设备
        public const int mFuncResetPipe = 0x0000000d;	// 复位USB管道
        public const int mFuncAbortPipe = 0x0000000e;   // 取消USB管道的数据请求
        public const int mFuncBufferMode = 0x00000020;	// 设定缓冲上传模式及查询缓冲区中的数据长度
        public const int mFuncBufferModeDn = 0x00000021;	// 设定缓冲下传模式及查询缓冲区中的数据长度
        public const int mFuncGetVersionEx = 0x00000022;	// 获取驱动程序版本号及芯片型号

        // USB设备标准请求代码
        public const int mUSB_CLR_FEATURE = 0x01;
        public const int mUSB_SET_FEATURE = 0x03;
        public const int mUSB_GET_STATUS = 0x00;
        public const int mUSB_SET_ADDRESS = 0x05;
        public const int mUSB_GET_DESCR = 0x06;
        public const int mUSB_SET_DESCR = 0x07;
        public const int mUSB_GET_CONFIG = 0x08;
        public const int mUSB_SET_CONFIG = 0x09;
        public const int mUSB_GET_INTERF = 0x0a;
        public const int mUSB_SET_INTERF = 0x0b;
        public const int mUSB_SYNC_FRAME = 0x0c;

        // CH341控制传输的厂商专用请求类型
        public const int mCH341_VENDOR_READ = 0xC0;		// 通过控制传输实现的CH341厂商专用读操作
        public const int mCH341_VENDOR_WRITE = 0x40;        // 通过控制传输实现的CH341厂商专用写操作

        public const int mCH341A_CMD_I2C_STREAM = 0xAA;		// I2C接口的命令包,从次字节开始为I2C命令流
        public const int mCH341A_CMD_UIO_STREAM = 0xAB;		// UIO接口的命令包,从次字节开始为命令流
        public const int mCH341A_CMD_PIO_STREAM = 0xAE;     // PIO接口的命令包,从次字节开始为数据流

        // CH341A控制传输的厂商专用请求代码
        public const int mCH341A_BUF_CLEAR = 0xB2;		// 清除未完成的数据
        public const int mCH341A_I2C_CMD_X = 0x54;		// 发出I2C接口的命令,立即执行
        public const int mCH341A_DELAY_MS = 0x5E;		// 以亳秒为单位延时指定时间
        public const int mCH341A_GET_VER = 0x5F;        // 获取芯片版本

        public const int mCH341A_CMD_I2C_STM_STA = 0x74;		// I2C接口的命令流:产生起始位
        public const int mCH341A_CMD_I2C_STM_STO = 0x75;		// I2C接口的命令流:产生停止位
        public const int mCH341A_CMD_I2C_STM_OUT = 0x80;		// I2C接口的命令流:输出数据,位5-位0为长度,后续字节为数据,0长度则只发送一个字节并返回应答
        public const int mCH341A_CMD_I2C_STM_IN = 0xC0;		// I2C接口的命令流:输入数据,位5-位0为长度,0长度则只接收一个字节并发送无应答
        public const int mCH341A_CMD_I2C_STM_MAX = ((0x3F < mCH347_PACKET_LENGTH) ? 0x3F : mCH347_PACKET_LENGTH);	// I2C接口的命令流单个命令输入输出数据的最大长度
        public const int mCH341A_CMD_I2C_STM_SET = 0x60;		// I2C接口的命令流:设置参数,位2=SPI的I/O数(0=单入单出,1=双入双出),位1位0=I2C速度(00=低速,01=标准,10=快速,11=高速)
        public const int mCH341A_CMD_I2C_STM_US = 0x40;		// I2C接口的命令流:以微秒为单位延时,位3-位0为延时值
        public const int mCH341A_CMD_I2C_STM_MS = 0x50;		// I2C接口的命令流:以亳秒为单位延时,位3-位0为延时值
        public const int mCH341A_CMD_I2C_STM_DLY = 0x0F;		// I2C接口的命令流单个命令延时的最大值
        public const int mCH341A_CMD_I2C_STM_END = 0x00;		// I2C接口的命令流:命令包提前结束

        public const int mCH341A_CMD_UIO_STM_IN = 0x00;		// UIO接口的命令流:输入数据D7-D0
        public const int mCH341A_CMD_UIO_STM_DIR = 0x40;		// UIO接口的命令流:设定I/O方向D5-D0,位5-位0为方向数据
        public const int mCH341A_CMD_UIO_STM_OUT = 0x80;	// UIO接口的命令流:输出数据D5-D0,位5-位0为数据
        public const int mCH341A_CMD_UIO_STM_US = 0xC0;		// UIO接口的命令流:以微秒为单位延时,位5-位0为延时值
        public const int mCH341A_CMD_UIO_STM_END = 0x20;		// UIO接口的命令流:命令包提前结束

        public const int MAX_DEVICE_PATH_SIZE = 128;			// 设备名称的最大字符数
        public const int MAX_DEVICE_ID_SIZE = 64;           // 设备ID的最大字符数

        //驱动接口
        public const int CH347_USB_VENDOR = 0;
        public const int CH347_USB_HID = 2;
        public const int CH347_USB_VCP = 3;

        //CH347_USB_VENDOR支持CH341/7
        public const int CHIP_TYPE_CH341 = 0;
        public const int CHIP_TYPE_CH347 = 1;
        public const int CHIP_TYPE_CH347F = 2;
        public const int CHIP_TYPE_CH347T = CHIP_TYPE_CH347;

        //芯片功能接口类型
        public const int CH347_FUNC_UART = 0;
        public const int CH347_FUNC_SPI_IIC = 1;
        public const int CH347_FUNC_JTAG_IIC = 2;
        public const int CH347_FUNC_JTAG_IIC_SPI = 3; //CH347F

        public const int DEFAULT_READ_TIMEOUT = 500;  //默认读超时毫秒数
        public const int DEFAULT_WRITE_TIMEOUT = 500;  //默认写超时毫秒数

        public const int mCH347_PACKET_LENGTH = 512;        // CH347支持的数据包的长度

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347OpenDevice")]
        public static extern IntPtr CH347OpenDevice(  // 打开CH347设备,返回句柄,出错则无效
                             UInt32 iIndex);  // 指定CH347设备序号,0对应第一个设备

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347CloseDevice")]
        public static extern bool CH347CloseDevice(  // 关闭CH347设备
                                      UInt32 iIndex);  // 指定CH347设备序号

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347GetDeviceInfor")]
        public static extern bool CH347GetDeviceInfor( // 获取设备信息
                              UInt32 iIndex,
                              ref DEV_INFOR DevInformation);

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347GetChipType")]
        public static extern byte CH347GetChipType(  // 获取CH347芯片类型:CHIP_TYPE_CH347T/CHIP_TYPE_CH347F
                                      UInt32 iIndex);  // 指定CH347设备序号

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347GetVersion")]
        public static extern bool CH347GetVersion(
                      UInt32 iIndex,
                      ref byte iDriverVer,
                      ref byte iDLLVer,
                      ref byte ibcdDevice,
                      ref byte iChipType); //CHIP_TYPE_CH341/7



        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate void mPCH347_NOTIFY_ROUTINE(// 设备插拔通知事件回调程序
                                                UInt32 iEventStatus);// 设备插拔事件和当前状态(在下行定义): 0=设备拔出事件, 3=设备插入事件

        public const int CH347_DEVICE_ARRIVAL = 3;  // 设备插入事件,已经插入
        public const int CH347_DEVICE_REMOVE_PEND = 1;      // 设备将要拔出
        public const int CH347_DEVICE_REMOVE = 0;   // 设备拔出事件,已经拔出

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SetDeviceNotify")]
        public static extern bool CH347SetDeviceNotify(                       // 设定设备事件通知程序
                                      UInt32 iIndex,                          // 指定设备序号,0对应第一个设备
                                      ref byte iDeviceID,                     // 可选参数,指向字符串,指定被监控的设备的ID,字符串以\0终止
                                      mPCH347_NOTIFY_ROUTINE iNotifyRoutine); // 指定设备事件回调程序,为NULL则取消事件通知,否则在检测到事件时调用该程序

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347ReadData")]
        public static extern bool CH347ReadData( // 读取USB数据块
                                      UInt32 iIndex,        // 指定设备序号
                                      ref byte[] oBuffer,   // 指向一个足够大的缓冲区,用于保存读取的数据
                                      ref UInt32 ioLength); // 指向长度单元,输入时为准备读取的长度,返回后为实际读取的长度

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347WriteData")]
        public static extern bool CH347WriteData( // 写取USB数据块
                                      UInt32 iIndex,        // 指定设备序号
                                      ref byte[] oBuffer,   // 指向一个足够大的缓冲区,用于保存读取的数据
                                      ref UInt32 ioLength); // 指向长度单元,输入时为准备读取的长度,返回后为实际读取的长度

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SetTimeout")]
        public static extern bool CH347SetTimeout( // 设置USB数据读写的超时
                                      UInt32 iIndex,        // 指定设备序号
                                      UInt32 iWriteTimeout, // 指定USB写出数据块的超时时间,以毫秒mS为单位,0xFFFFFFFF指定不超时(默认值)
                                      UInt32 iReadTimeout); // 指定USB读取数据块的超时时间,以毫秒mS为单位,0xFFFFFFFF指定不超时(默认值)

        /***************SPI********************/

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_Init")]
        public static extern bool CH347SPI_Init( // SPI控制器初始化
                                      UInt32 iIndex,
                                      ref SPI_CONFIG SpiCfg);

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_SetFrequency")]
        public static extern bool CH347SPI_SetFrequency( //CH347F设置SPI时钟频率。iSpiSpeedHz= 0=60MHz,  1=30MHz,  2=15MHz,  3=7.5MHz,  4=3.75MHz,  5=1.875MHz,  6=937.5KHz， 7=468.75KHz
                                      UInt32 iIndex,
                                      UInt32 iSpiSpeedHz);

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_SetDataBits")]
        public static extern bool CH347SPI_SetDataBits( //CH347F设置SPI支持数据位数.
                                      UInt32 iIndex,
                                      byte iDataBits);  //iDataBits= 0:8bit, 1:16bit

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_GetCfg")]
        public static extern bool CH347SPI_GetCfg( //获取SPI控制器配置信息
                                      UInt32 iIndex,
                                      ref SPI_CONFIG SpiCfg);

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_ChangeCS")]
        public static extern bool CH347SPI_ChangeCS( //设置片选状态,使用前需先调用CH347SPI_Init对CS进行设置
                                      UInt32 iIndex, // 指定设备序号
                                      byte iStatus); // 0=撤消片选,1=设置片选

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_SetChipSelect")]
        public static extern bool CH347SPI_SetChipSelect(       //设置SPI片选
                                      UInt32 iIndex,            // 指定设备序号
                                      UInt16 iEnableSelect,     // 低八位为CS1，高八位为CS2; 字节值为1=设置CS,为0=忽略此CS设置
                                      UInt16 iChipSelect,       // 低八位为CS1，高八位为CS2;片选输出,0=撤消片选,1=设置片选
                                      UInt32 iIsAutoDeativeCS,  // 低16位为CS1，高16位为CS2;操作完成后是否自动撤消片选
                                      UInt32 iActiveDelay,      // 低16位为CS1，高16位为CS2;设置片选后执行读写操作的延时时间,单位us
                                      UInt32 iDelayDeactive);   // 低16位为CS1，高16位为CS2;撤消片选后执行读写操作的延时时间,单位us

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_Write")]
        public static extern bool CH347SPI_Write(             //SPI4写数据
                                      UInt32 iIndex,          // 指定设备序号	
                                      UInt32 iChipSelect,     // 片选控制, 位7为0则忽略片选控制, 位7为1进行片选操作
                                      UInt32 iLength,         // 准备传输的数据字节数	
                                      UInt32 iWriteStep,      // 准备读取的单个块的长度
                                      byte[] ioBuffer);   // 指向一个缓冲区,放置准备从MOSI写出的数据);

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_Read")]
        public static extern bool CH347SPI_Read(              // SPI4读数据.无需先写数据，效率较CH347SPI_WriteRead高很多
                                      UInt32 iIndex,          // 指定设备序号	
                                      UInt32 iChipSelect,     // 片选控制, 位7为0则忽略片选控制, 位7为1进行片选操作
                                      UInt32 oLength,         // 准备发出的字节数	
                                      UInt32 iLength,     // 准备读入的数据字节数
                                      byte[] ioBuffer);   // 指向一个缓冲区,放置准备从DOUT写出的数据,返回后是从DIN读入的数据

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SPI_WriteRead")]
        public static extern bool CH347SPI_WriteRead(         // 处理SPI数据流,4线接口
                                      UInt32 iIndex,          // 指定设备序号	
                                      UInt32 iChipSelect,     // 片选控制, 位7为0则忽略片选控制, 位7为1进行片选操作
                                      UInt32 iLength,     // 准备传输的数据字节数
                                      byte[] ioBuffer);   // 指向一个缓冲区,放置准备从DOUT写出的数据,返回后是从DIN读入的数据

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347StreamSPI4")]
        public static extern bool CH347StreamSPI4(            // 处理SPI数据流,4线接口
                                      UInt32 iIndex,          // 指定设备序号	
                                      UInt32 iChipSelect,     // 片选控制, 位7为0则忽略片选控制, 位7为1进行片选操作
                                      UInt32 iLength,         // 准备传输的数据字节数
                                      byte[] ioBuffer);   // 指向一个缓冲区,放置准备从DOUT写出的数据,返回后是从DIN读入的数据

        /***************JTAG********************/

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_INIT")]
        public static extern bool CH347Jtag_INIT(       //JTAG接口初始化，设置模式及速度
                                      UInt32 iIndex,    //指定设备序号
                                      byte iClockRate); //通信速度；有效值为0-5，值越大通信速度越快

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_GetCfg")]
        public static extern bool CH347Jtag_GetCfg(       //获取Jtag速度设置
                                      UInt32 iIndex,      //指定设备序号
                                      IntPtr iClockRate); //通信速度；有效值为0-5，值越大通信速度越快

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_TmsChange")]
        public static extern bool CH347Jtag_TmsChange(    //改变TMS的值来进行状态切换
                                      UInt32 iIndex,      //设备序号
                                      ref byte tmsValue,  //进行切换的TMS位值,以字节为单位
                                      UInt32 Step,        //tmsValue内存储的TMS有效位数
                                      UInt32 Skip);       //有效起始位

        //在shift-dr/ir状态进行读写，执行完切至Exit DR/IR
        //状态机:Shift-DR/IR.RW.->Exit DR/IR
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_IoScan")]
        public static extern bool CH347Jtag_IoScan(
                                      UInt32 iIndex,      //设备序号
                                      ref byte DataBits,  //需要进行传输的数据位
                                      UInt32 DataBitsNb,  //需要传输数据的位数
                                      bool IsRead);       //是否需要读取数据

        //切至shift-dr/ir状态进行读写,执行完成后,如是最后一包，则切至Exit DR/IR;如果不是,则停在Shift-DR/IR
        //状态机:Shift-DR/IR.RW.->Exit DR/IR
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_IoScanT")]
        public static extern bool CH347Jtag_IoScanT(
                                      UInt32 iIndex,      //设备序号
                                      ref byte DataBits,  //需要进行传输的数据位
                                      UInt32 DataBitsNb,  //需要传输数据的位数
                                      bool IsRead,        //是否需要读取数据
                                      bool IsLastPkt);    // 是否为最后一包   

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_Reset")]
        public static extern Int32 CH347Jtag_Reset(       //CH347 复位Tap状态函数.连续六个以上TCK且TMS为高将可将状态机置为Test-Logic Reset状态
                                       UInt32 iIndex);

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_ResetTrst")]
        public static extern bool CH347Jtag_ResetTrst(   //CH347 操作TRST完成硬件复位
                                      UInt32 iIndex,
                                      bool TRSTLevel);

        //位带方式JTAG IR/DR数据读写.适用于少量数据的读写。如指令操作、状态机切换等控制类传输。如批量数据传输，建议使用CH347Jtag_WriteRead_Fast
        //命令包以4096字节为单位批量读写
        //状态机:Run-Test->Shift-IR/DR..->Exit IR/DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_WriteRead")]
        public static extern bool CH347Jtag_WriteRead(
                                      UInt32 iIndex,              // 指定设备序号
                                      bool IsDR,                  // =TRUE: DR数据读写,=FALSE:IR数据读写
                                      UInt32 iWriteBitLength,     // 写长度,准备写出的长度
                                      ref byte[] iWriteBitBuffer, // 指向一个缓冲区,放置准备写出的数据	
                                      ref Int32 oReadBitLength,   // 指向长度单元,返回后为实际读取的长度
                                      ref byte[] oReadBitBuffer); // 指向一个足够大的缓冲区,用于保存读取的数据

        //JTAG IR/DR数据批量读写,用于多字节连续读写。如JTAG固件下载操作。因硬件有4K缓冲区，如先写后读，长度不超过4096字节。缓冲区大小可自行调整
        //状态机:Run-Test->Shift-IR/DR..->Exit IR/DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_WriteRead_Fast")]
        public static extern bool CH347Jtag_WriteRead_Fast(
                                      UInt32 iIndex,              // 指定设备序号
                                      bool IsDR,                  // =TRUE: DR数据读写,=FALSE:IR数据读写
                                      UInt32 iWriteBitLength,     // 写长度,准备写出的长度
                                      ref byte[] iWriteBitBuffer, // 指向一个缓冲区,放置准备写出的数据	
                                      ref UInt32 oReadBitLength,  // 指向长度单元,返回后为实际读取的长度
                                      ref byte[] oReadBitBuffer); // 指向一个足够大的缓冲区,用于保存读取的数据

        //位带方式JTAG IR/DR数据读写.适用于少量数据的读写。如指令操作、状态机切换等控制类传输。如批量数据传输，建议使用CH347Jtag_WriteRead_Fast
        //命令包以4096字节为单位批量读写
        //状态机:Run-Test-> Shift-IR/DR..->Exit IR/DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_WriteReadEx")]
        public static extern bool CH347Jtag_WriteReadEx(
                                      UInt32 iIndex,              // 指定设备序号
                                      bool IsInDrOrIr,            // =TRUE: 在SHIFT-DR/IR状态进行数据交互  ==FALSE: Run-Test->Shift-IR/DR.进行数据交互.->Exit IR/DR -> Run-Test
                                      bool IsDR,                  // =TRUE: DR数据读写,=FALSE:IR数据读写
                                      UInt32 iWriteBitLength,     // 写长度,准备写出的长度
                                      ref byte[] iWriteBitBuffer, // 指向一个缓冲区,放置准备写出的数据	
                                      ref UInt32 oReadBitLength,  // 指向长度单元,返回后为实际读取的长度
                                      ref byte[] oReadBitBuffer); // 指向一个足够大的缓冲区,用于保存读取的数据

        //JTAG IR/DR数据批量读写,用于多字节连续读写。如JTAG固件下载操作。因硬件有4K缓冲区，如先写后读，长度不超过4096字节。缓冲区大小可自行调整
        //状态机:Run-Test->Shift-IR/DR..->Exit IR/DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_WriteRead_FastEx")]
        public static extern bool CH347Jtag_WriteRead_FastEx(
                                      UInt32 iIndex,              // 指定设备序号
                                      bool IsInDrOrIr,            // =TRUE: 在SHIFT-DR/IR状态进行数据交互  ==FALSE: Run-Test->Shift-IR/DR.进行数据交互.->Exit IR/DR -> Run-Test								
                                      bool IsDR,                  // =TRUE: DR数据读写,=FALSE:IR数据读写
                                      UInt32 iWriteBitLength,     // 写长度,准备写出的长度
                                      ref byte[] iWriteBitBuffer, // 指向一个缓冲区,放置准备写出的数据	
                                      ref UInt32 oReadBitLength,  // 指向长度单元,返回后为实际读取的长度
                                      ref byte[] oReadBitBuffer); // 指向一个足够大的缓冲区,用于保存读取的数据

        //切换JTAG状态机
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_SwitchTapState")]
        public static extern bool CH347Jtag_SwitchTapState(
                                      byte TapState);

        //JTAG DR写,以字节为单位,用于多字节连续读写。如JTAG固件下载操作。
        //状态机:Run-Test->Shift-DR..->Exit DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_ByteWriteDR")]
        public static extern bool CH347Jtag_ByteWriteDR(
                                      UInt32 iIndex,              // 指定设备序号									
                                      UInt32 iWriteLength,        // 写长度,准备写出的字节长度
                                      ref byte[] iWriteBuffer);   // 指向一个缓冲区,放置准备写出的数据	

        //JTAG DR读,以字节为单位,多字节连续读。
        //状态机:Run-Test->Shift-DR..->Exit DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_ByteReadDR")]
        public static extern bool CH347Jtag_ByteReadDR(
                                      UInt32 iIndex,              // 指定设备序号									
                                      ref UInt32 oReadLength,     // 指向长度单元,返回后为实际读取的字节长度
                                      ref byte[] oReadBuffer);    // 指向一个足够大的缓冲区,用于保存读取的数据

        //JTAG IR写,以字节为单位,多字节连续写。
        //状态机:Run-Test->Shift-IR..->Exit IR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_ByteWriteIR")]
        public static extern bool CH347Jtag_ByteWriteIR(
                                      UInt32 iIndex,              // 指定设备序号									
                                      UInt32 iWriteLength,        // 写长度,准备写出的字节长度
                                      ref byte[] iWriteBuffer);   // 指向一个缓冲区,放置准备写出的数据										

        //JTAG IR读,以字节为单位,多字节连续读写。
        //状态机:Run-Test->Shift-IR..->Exit IR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_ByteReadIR")]
        public static extern bool CH347Jtag_ByteReadIR(
                                      UInt32 iIndex,              // 指定设备序号									
                                      ref UInt32 oReadLength,     // 指向长度单元,返回后为实际读取的字节长度
                                      ref byte[] oReadBuffer);    // 指向一个足够大的缓冲区,用于保存读取的数据

        //位带方式JTAG DR数据写.适用于少量数据的读写。如指令操作、状态机切换等控制类传输。如批量数据传输，建议使用USB20Jtag_ByeWriteDR
        //状态机:Run-Test->Shift-DR..->Exit DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_BitWriteDR")]
        public static extern bool CH347Jtag_BitWriteDR(
                                      UInt32 iIndex,              // 指定设备序号									
                                      UInt32 iWriteBitLength,     // 指向长度单元,返回后为实际读取的字节长度
                                      ref byte[] iWriteBitBuffer);// 指向一个足够大的缓冲区,用于保存读取的数据

        //位带方式JTAG IR数据写.适用于少量数据的读写。如指令操作、状态机切换等控制类传输。如批量数据传输，建议使用USB20Jtag_ByteWriteIR
        //状态机:Run-Test->Shift-IR..->Exit IR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_BitWriteIR")]
        public static extern bool CH347Jtag_BitWriteIR(
                                      UInt32 iIndex,               // 指定设备序号									
                                      UInt32 iWriteBitLength,      // 指向长度单元,返回后为实际读取的字节长度
                                      ref byte[] iWriteBitBuffer); // 指向一个足够大的缓冲区,用于保存读取的数据

        //位带方式JTAG IR数据读.适用于少量数据的读写。如指令操作、状态机切换等。如批量数据传输，建议使用USB20Jtag_ByteReadIR
        //状态机:Run-Test->Shift-IR..->Exit IR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_BitReadIR")]
        public static extern bool CH347Jtag_BitReadIR(
                                      UInt32 iIndex,               // 指定设备序号									
                                      ref UInt32 oReadBitLength,   // 指向长度单元,返回后为实际读取的字节长度
                                      ref byte[] oReadBitBuffer);  // 指向一个足够大的缓冲区,用于保存读取的数据

        //位带方式JTAG DR数据读.适用于少量数据的读写。如批量和高速数据传输，建议使用USB20Jtag_ByteReadDR
        //状态机:Run-Test->Shift-DR..->Exit DR -> Run-Test
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Jtag_BitReadDR")]
        public static extern bool CH347Jtag_BitReadDR(
                                      UInt32 iIndex,               // 指定设备序号									
                                      ref UInt32 oReadBitLength,   // 指向长度单元,返回后为实际读取的字节长度
                                      ref byte[] oReadBitBuffer);  // 指向一个足够大的缓冲区,用于保存读取的数据

        /***************GPIO********************/


        //获取CH347的GPIO方向和引脚电平值
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347GPIO_Get")]
        public static extern bool CH347GPIO_Get(
                                      UInt32 iIndex,       // 指定设备序号
                                      ref byte iDir,       // 引脚方向:GPIO0-7对应位0-7.0：输入；1：输出
                                      ref byte iData);     // GPIO0电平:GPIO0-7对应位0-7,0：低电平；1：高电平)

        //设置CH347的GPIO方向和引脚电平值 
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347GPIO_Set")]
        public static extern bool CH347GPIO_Set(
                                      UInt32 iIndex,       // 指定设备序号
                                      byte iEnable,        // 数据有效标志:对应位0-7,对应GPIO0-7.
                                      byte iSetDirOut,     // 设置I/O方向,某位清0则对应引脚为输入,某位置1则对应引脚为输出.GPIO0-7对应位0-7.
                                      byte iSetDataOut);   // 输出数据,如果I/O方向为输出,那么某位清0时对应引脚输出低电平,某位置1时对应引脚输出高电平


        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate void mPCH347_INT_ROUTINE(// 中断服务程序
                                                UInt32 iStatus);// 中断状态数据,参考下面的位说明
                                                                // 8个字节GPIO0-7引脚状态.每字节位定义如下:
                                                                // 位7：当前的GPIO0方向，0：输入；1：输出；
                                                                // 位6：当前的GPIO0电平，0：低电平；1：高电平；
                                                                // 位5：当前的GPIO0是否设置为中断，0：查询模式；1：中断模式；
                                                                // 位4-3：设置GPIO0的中断模式，00：下降沿触发；01：上升沿触发;10：双边沿触发；11: 保留;
                                                                // 位2-0：保留；

        // 设定GPIO中断服务程序
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347SetIntRoutine")]
        public static extern bool CH347SetIntRoutine(
                                      UInt32 iIndex,                   // 指定设备序号
                                      byte Int0PinN,                   // 中断0 GPIO引脚号,大于7:不启用此中断源; 为0-7对应gpio0-7
                                      byte Int0TripMode,               // 中断0类型: 00:下降沿触发; 01:上升沿触发; 02:双边沿触发; 03:保留;
                                      byte Int1PinN,                   // 中断1 GPIO引脚号,大于7则不启用此中断源,为0-7对应gpio0-7
                                      byte Int1TripMode,               // 中断1类型: 00:下降沿触发; 01:上升沿触发; 02:双边沿触发; 03:保留;
                                      mPCH347_INT_ROUTINE iIntRoutine);// 指定中断服务程序,为NULL则取消中断服务,否则在中断时调用该程序

        // 读取中断数据
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347ReadInter")]
        public static extern bool CH347ReadInter(
                                      UInt32 iIndex,      // 指定设备序号
                                      ref byte iStatus);  // 指向8字节单元,分别为GPIO0-7引脚状态,每个字节位说明参考中断服务程序iStatus位说明 

        // 放弃中断数据读操作
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347AbortInter")]
        public static extern bool CH347AbortInter(
                                      UInt32 iIndex);  // 指定设备序号

        //进入IAP固件升级模式
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347StartIapFwUpate")]
        public static extern bool CH347StartIapFwUpate(
                                      UInt32 iIndex,
                                      UInt32 FwSize); // 固件长度

        /**************HID/VCP串口**********************/

        //打开串口
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_Open")]
        public static extern IntPtr CH347Uart_Open(
                                        UInt32 iIndex);

        //关闭串口
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_Close")]
        public static extern bool CH347Uart_Close(
                                      UInt32 iIndex);

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_SetDeviceNotify")]
        public static extern bool CH347Uart_SetDeviceNotify(                    // 设定设备事件通知程序
                                      UInt32 iIndex,                            // 指定设备序号,0对应第一个设备
                                      ref byte iDeviceID,                       // 可选参数,指向字符串,指定被监控的设备的ID,字符串以\0终止
                                      mPCH347_NOTIFY_ROUTINE iNotifyRoutine);   // 指定设备事件回调程序,为NULL则取消事件通知,否则在检测到事件时调用该程序

        //获取UART硬件配置
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_GetCfg")]
        public static extern bool CH347Uart_GetCfg(
                                      UInt32 iIndex,         // 指定设备序号
                                      ref UInt32 BaudRate,   // 波特率
                                      ref byte ByteSize,     // 数据位数(5,6,7,8,16)
                                      ref byte Parity,       // 校验位(0：None; 1：Odd; 2：Even; 3：Mark; 4：Space)
                                      ref byte StopBits,     // 停止位数(0：1停止位; 1：1.5停止位; 2：2停止位)；
                                      ref byte ByteTimeout); // 字节超时

        //设置UART配置								   
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_Init")]
        public static extern bool CH347Uart_Init(
                                      UInt32 iIndex,         // 指定设备序号
                                      UInt32 BaudRate,       // 波特率
                                      byte ByteSize,         // 数据位数(5,6,7,8,16)
                                      byte Parity,           // 校验位(0：None; 1：Odd; 2：Even; 3：Mark; 4：Space)
                                      byte StopBits,         // 停止位数(0：1停止位; 1：1.5停止位; 2：2停止位)；
                                      byte ByteTimeout);     // 字节超时时间,单位100uS

        // 设置USB数据读写的超时
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_SetTimeout")]
        public static extern bool CH347Uart_SetTimeout(
                                      UInt32 iIndex,         // 指定设备序号
                                      UInt32 iWriteTimeout,  // 指定USB写出数据块的超时时间,以毫秒mS为单位,0xFFFFFFFF指定不超时(默认值)
                                      UInt32 iReadTimeout);  // 指定USB读取数据块的超时时间,以毫秒mS为单位,0xFFFFFFFF指定不超时(默认值)

        // 读取数据块
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_Read")]
        public static extern bool CH347Uart_Read(
                                      UInt32 iIndex,         // 指定设备序号
                                      ref byte[] oBuffer,    // 指向一个足够大的缓冲区,用于保存读取的数据
                                      ref UInt32 ioLength);  // 指向长度单元,输入时为准备读取的长度,返回后为实际读取的长度

        // 写出数据块
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_Write")]
        public static extern bool CH347Uart_Write(
                                      UInt32 iIndex,         // 指定设备序号
                                      ref byte[] iBuffer,    // 指向一个缓冲区,放置准备写出的数据
                                      ref UInt32 ioLength);  // 指向长度单元,输入时为准备写出的长度,返回后为实际写出的长度

        //查询读缓冲区有多少字节未取
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_QueryBufUpload")]
        public static extern bool CH347Uart_QueryBufUpload(
                                      UInt32 iIndex,        // 指定设备序号
                                      UInt64 RemainBytes); // 读缓冲区未取字节数

        //获取设备信息
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347Uart_GetDeviceInfor")]
        public static extern bool CH347Uart_GetDeviceInfor(
                                      UInt32 iIndex,
                                      DEV_INFOR DevInformation);

        /********IIC***********/

        // I2C设置
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347I2C_Set")]
        public static extern bool CH347I2C_Set(
                                      UInt32 iIndex,  // 指定设备序号
                                      UInt32 iMode);  // 指定模式,见下行
                                                      // 位1-位0: I2C接口速度/SCL频率, 00=低速/20KHz,01=标准/100KHz(默认值),10=快速/400KHz,11=高速/750KHz
                                                      // 其它保留,必须为0

        //Set I2C Clock Stretch
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347I2C_SetStretch")]
        public static extern bool CH347I2C_SetStretch(
                                      UInt32 iIndex, // 指定设备序号
                                      bool iEnable); // I2C Clock Stretch enable, 1:enable,0:disable

        // 设置硬件异步延时,调用后很快返回,而在下一个流操作之前延时指定毫秒数
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347I2C_SetDelaymS")]
        public static extern bool CH347I2C_SetDelaymS(
                                      UInt32 iIndex,     // 指定设备序号
                                      UInt32 iDelay);    // 指定延时的毫秒数

        // 处理I2C数据流,2线接口,时钟线为SCL引脚,数据线为SDA引脚
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347StreamI2C")]
        public static extern bool CH347StreamI2C(
                                      UInt32 iIndex,           // 指定设备序号
                                      UInt32 iWriteLength,     // 准备写出的数据字节数
                                      byte[] iWriteBuffer, // 指向一个缓冲区,放置准备写出的数据,首字节通常是I2C设备地址及读写方向位
                                      UInt32 iReadLength,      // 准备读取的数据字节数
                                      byte[] oReadBuffer); // 指向一个缓冲区,返回后是读入的数据

        [DllImport("CH347DLL.DLL", EntryPoint = "CH347StreamI2C_RetACK")]
        public static extern bool CH347StreamI2C_RetACK(       // 处理I2C数据流,2线接口,时钟线为SCL引脚,数据线为SDA引脚(准双向I/O),速度约56K字节,并返回主机端获取到的ACK数量
                                      UInt32 iIndex,           // 指定CH347设备序号
                                      UInt32 iWriteLength,     // 准备写出的数据字节数
                                      byte[] iWriteBuffer, // 指向一个缓冲区,放置准备写出的数据,首字节通常是I2C设备地址及读写方向位
                                      UInt32 iReadLength,      // 准备读取的数据字节数
                                      byte[] oReadBuffer,  // 指向一个缓冲区,返回后是读入的数据
                                      UInt32 rAckCount);   // 指向读写返回的ACK值
        public enum EEPROM_TYPE
        {// EEPROM型号
            ID_24C01,
            ID_24C02,
            ID_24C04,
            ID_24C08,
            ID_24C16,
            ID_24C32,
            ID_24C64,
            ID_24C128,
            ID_24C256,
            ID_24C512,
            ID_24C1024,
            ID_24C2048,
            ID_24C4096
        }

        // 从EEPROM中读取数据块,速度约56K字节
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347ReadEEPROM")]
        public static extern bool CH347ReadEEPROM(
                                      UInt32 iIndex,         // 指定设备序号
                                      EEPROM_TYPE iEepromID, // 指定EEPROM型号
                                      UInt32 iAddr,          // 指定数据单元的地址
                                      UInt32 iLength,        // 准备读取的数据字节数
                                      byte[] oBuffer);       // 指向一个缓冲区,返回后是读入的数据

        // 向EEPROM中写入数据块
        [DllImport("CH347DLL.DLL", EntryPoint = "CH347WriteEEPROM")]
        public static extern bool CH347WriteEEPROM(
                                      UInt32 iIndex,         // 指定设备序号
                                      EEPROM_TYPE iEepromID, // 指定EEPROM型号
                                      UInt32 iAddr,          // 指定数据单元的地址
                                      UInt32 iLength,        // 准备写出的数据字节数
                                      byte[] iBuffer);       // 指向一个缓冲区,放置准备写出的数据

    }
}
