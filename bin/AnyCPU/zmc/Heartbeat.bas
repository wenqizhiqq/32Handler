
'*************************************心跳相关变量定义************************
Global Heart_StarFlag                   '通讯标识变量
Global Heart_Status                     '通讯标识变量
Global CONST Heart_Time=200             '心跳超时时间
Global Heart_OutNum                     '急停OP数量
Global OutList_Address                  '急停OUTmodbus_long起始地址(Ps:3系列以下，自定义变量为24位浮点数，32位精度丢失，用modbus_long来代替)
GLOBAL CONST cVer=CONTROL
GLOBAL VerifyKey(128)

Heart_StarFlag =-1
Heart_Status = 0
Heart_OutNum = 10
OutList_Address =0
dim i,j

'key start
VerifyKey = "a1efb03e"
'key end

WHILE TRUE
	WAIT until Heart_StarFlag = 0		'等待PC软件连接
	wa Heart_Time						'PC连接之后，延时一个超时时间，避免上位
	if cVer>1400 and cVer<2619 THEN	'eci1408,2418,2618不支持modbus用法
						
		WHILE TRUE
			
			if Heart_Status = 0 then	Heart_Status = 1			'等待PC上修改通讯变量

			ticks = Heart_Time										'超时判断处理，等待PC上修改Heart_Flag = 0
			WAIT until ticks < 0 or Heart_Status=0 
			if Heart_Status = 1 THEN
				
				RAPIDSTOP(2)
				WAIT IDLE

				for i = 0 to  3
					for j=0 to 31
						if ((MODBUS_LONG(OutList_Address+i*2)>>j)and 1) THEN
							op(i*32+j, ON)
						ELSE
							op(i*32+j, OFF)
						ENDIF
					NEXT
				next
				Heart_StarFlag=-1
				Heart_Status = 0
				EXIT WHILE
			Endif
		WEND			
					
	ELSE
		
		WHILE TRUE
			
			if Heart_Status = 0 then	Heart_Status = 1			'等待PC上修改通讯变量
				
			ticks = Heart_Time										'超时判断处理，等待PC上修改Heart_Flag = 0
			WAIT until ticks < 0 or Heart_Status=0 
			if Heart_Status = 1 THEN
				RAPIDSTOP(2)
				WAIT IDLE
				
				for i = 0 to  3
					MODBUS_BIT(20000+i*32,20031+i*32)=MODBUS_LONG(OutList_Address+i*2)
				next
				Heart_StarFlag=-1
				Heart_Status = 0
				EXIT WHILE
			Endif
		WEND

	ENDIF
WEND
end