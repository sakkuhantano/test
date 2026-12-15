CREATE PROCEDURE [dbo].[spUTLRpt_MonthlyConsumption]
(
	@CompanyID VARCHAR(10),
	@LocationID VARCHAR(3),
	@PeriodFrom SMALLDATETIME='',
	@PeriodThru SMALLDATETIME='',
	@IncomeCode VARCHAR(10),
	@TenantIDFrom VARCHAR(10)='',
	@TenantIDThru VARCHAR(10)='',
	@MeterNoFrom VARCHAR(20)='',
	@MeterNoThru VARCHAR(20)='',
	@ReportOptions VARCHAR(1)='',
	@SendNo VARCHAR(10)='',
	@UpdateUser VARCHAR(50)='',
	@PercentageIndicator MONEY=0, @ARBillNo VARCHAR(10)=''
)
AS
SET NOCOUNT ON
-- spUTLRpt_MonthlyConsumption 'I00002012','R02','20220430','20220430','ELC','','','','',6
/*
DECLARE
	@CompanyID VARCHAR(10)='I00020022',
	@LocationID VARCHAR(3)='L01',
	@PeriodFrom SMALLDATETIME='2025-04-30',
	@PeriodThru SMALLDATETIME='2025-07-31',
	@IncomeCode VARCHAR(10)='GAS',
	@TenantIDFrom VARCHAR(10)='HIR02',
	@TenantIDThru VARCHAR(10)='HIR02',
	@MeterNoFrom VARCHAR(20)='',
	@MeterNoThru VARCHAR(20)='',
	@SendNo VARCHAR(10)='',@UpdateUser VARCHAR(50)='',
	@ReportOptions VARCHAR(1)='1', @PercentageIndicator MONEY=0, @ARBillNo VARCHAR(10)=''
*/
DECLARE @ActivePeriod AS SMALLDATETIME, @LastPeriod AS SMALLDATETIME
SET @ActivePeriod=ISNULL((SELECT a.ActivePeriod FROM M_Active_Period a WHERE a.AutoNum='UTL'+@CompanyID+@LocationID),'')
--SET @LastPeriod=DATEADD(day,-1,DATEADD(MONTH,-1,DATEADD(DAY,1,@Period)))
DECLARE @StartPeriod3Months AS SMALLDATETIME, @StartPeriod1Year AS SMALLDATETIME
--SET @StartPeriod3Months=DATEADD(day,-1,DATEADD(MONTH,-2,DATEADD(DAY,1,@Period)))
--SET @StartPeriod1Year=DATEADD(day,-1,DATEADD(MONTH,-11, DATEADD(DAY,1,@Period)))
DECLARE @V_PreparedBy VARCHAR(200) = '', @V_AcknowledgedBy VARCHAR(200) = '', @V_ApprovedBy VARCHAR(200) = ''
/*
 @ReportOptions=1 -> ALL DATA
 @ReportOptions=2 -> NOT Entried consumption
 @ReportOptions=3 -> Zero Consumption
 @ReportOptions=4 -> NOT Printed Billing Form
 @ReportOptions=5 -> NOT SEND billing
 @ReportOptions=6 -> breakdown consumption BY tenant
 @ReportOptions=7 -> summary monthly consumption
 */
IF @SendNo<>''
BEGIN
	SELECT TOP 1 
	@V_PreparedBy=ISNULL((SELECT swu.UserName FROM SysWebUser swu WHERE swu.employeeid=a.SendUser),a.SendUser),
	@V_AcknowledgedBy=CASE WHEN a.isDHApproved=1 THEN ISNULL((SELECT swu.UserName FROM SysWebUser swu WHERE swu.employeeid=a.DHApprovedUser),a.DHApprovedUser) ELSE '' END,
	@V_ApprovedBy=CASE WHEN a.isGMApproved=1 THEN ISNULL((SELECT swu.UserName FROM SysWebUser swu WHERE swu.employeeid=a.GMApprovedUser),a.GMApprovedUser) ELSE '' END
	FROM PIP_T_H_Billing a WHERE a.CompanyID=@CompanyID AND a.LocationID=@LocationID AND a.Flag='U' AND a.SendNo=@SendNo
END
ELSE 
BEGIN
	SET @V_PreparedBy=ISNULL((SELECT swu.UserName FROM syswebuser swu WHERE swu.employeeid=@UpdateUser),'')
	SET @V_AcknowledgedBy=ISNULL((SELECT b.Name FROM [dbo].[F_UTL_M_WorkFlow] ('UTL1','2', 0, @UpdateUser, '1',3) a JOIN M_HRD_Employee b ON a.ListEmployeeID=b.EmployeeID
								  WHERE a.SeqNo=20 ),'')
	SET @V_ApprovedBy=ISNULL((SELECT b.Name FROM [dbo].[F_UTL_M_WorkFlow] ('UTL1','2', 0, @UpdateUser, '1',3) a JOIN M_HRD_Employee b ON a.ListEmployeeID=b.EmployeeID
							  WHERE a.SeqNo=30 ),'')
END	

DECLARE @v_Period SMALLDATETIME=@PeriodFrom
IF @IncomeCode='ELC'
BEGIN
	CREATE TABLE #tmpConsumption_ELC
	(CompanyID VARCHAR(10), LocationID VARCHAR(3), TenantID VARCHAR(10), SuiteNo VARCHAR(10), MeterNo VARCHAR(50), RateGroup VARCHAR(20), 
	Wattage MONEY, MeterFactor MONEY, Beginning1 MONEY, Beginning2 MONEY, Ending1 MONEY, Ending2 MONEY, Usage1 MONEY, Usage2 MONEY,
	TotalAmount MONEY, MeterUsage1 MONEY, MeterUsage2 MONEY, FeeMeter MONEY, FeeUsage1 MONEY, FeeUsage2 MONEY, FeeBPJU MONEY, 
	FeeAdmin MONEY, TotalPrevious MONEY, Usage1Previous MONEY, Usage2Previous MONEY, Avg3Months MONEY, Usage1Avg3Months MONEY, 
	Usage2Avg3Months MONEY, Avg1Year MONEY, Usage1Avg1Year MONEY, Usage2Avg1Year MONEY, BillNo VARCHAR(10), ARBillNo VARCHAR(10), [Period] SMALLDATETIME, 
	SeqNo INT, IsConsumption BIT, PrintCode TINYINT, [Status] TINYINT, SendNo VARCHAR(10), InvoiceNo VARCHAR(10))
	 
	WHILE @v_Period<=@PeriodThru
	BEGIN
		INSERT #tmpConsumption_ELC
		SELECT * FROM
		(
		SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, a.RateGroup, a.Wattage, a.MeterFactor,
		a.Beginning1, a.Beginning2, a.Beginning1 Ending1, a.Beginning2 Ending2, Usage1=CAST(0 AS MONEY), Usage2=CAST(0 AS MONEY),
		TotalAmount=CAST(0 AS MONEY), MeterUsage1=CAST(0 AS MONEY), MeterUsage2=CAST(0 AS MONEY), FeeMeter=CAST(0 AS MONEY),
		FeeUsage1=CAST(0 AS MONEY), FeeUsage2=CAST(0 AS MONEY), FeeBPJU=CAST(0 AS MONEY), FeeAdmin=CAST(0 AS MONEY),
		TotalPrevious=CAST(0 AS MONEY), Usage1Previous=CAST(0 AS MONEY), Usage2Previous=CAST(0 AS MONEY),
		Avg3Months=CAST(0 AS MONEY), Usage1Avg3Months=CAST(0 AS MONEY), Usage2Avg3Months=CAST(0 AS MONEY),
		Avg1Year=CAST(0 AS MONEY), Usage1Avg1Year=CAST(0 AS MONEY), Usage2Avg1Year=CAST(0 AS MONEY),
		BillNo=CAST('' AS VARCHAR(10)), ARBillNo=CAST('' AS VARCHAR(10)), @v_Period [Period],
		SeqNo=ROW_NUMBER() OVER (PARTITION BY a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo ORDER BY a.EndDate DESC), 
		0 IsConsumption, 0 PrintCode, 0 [Status], '' SendNo, InvoiceNo=''
		FROM UTL_M_ELC_Meter a 
		WHERE a.TenantID BETWEEN CASE WHEN @TenantIDFrom='' THEN a.TenantID ELSE @TenantIDFrom END AND CASE WHEN @TenantIDThru='' THEN a.TenantID ELSE @TenantIDThru END 
		AND a.MeterNo BETWEEN CASE WHEN @MeterNoFrom='' THEN a.MeterNo ELSE @MeterNoFrom END AND CASE WHEN @MeterNoThru='' THEN a.MeterNo ELSE @MeterNoThru END 
		AND a.CompanyID=@CompanyID AND a.LocationID=@LocationID
		AND a.StartDate<=@v_Period
		AND ((a.EndDate='' AND @v_Period=@ActivePeriod) OR 
			(@v_Period<@ActivePeriod AND (a.EndDate='' OR CONVERT(VARCHAR(6),a.EndDate,112)>=CONVERT(VARCHAR(6),@v_Period,112)))
		)
		) a WHERE a.SeqNo=1
		UPDATE A SET a.Beginning1=b.Beginning1, a.Beginning2=b.Beginning2, a.Ending1=b.Ending1, a.Ending2=b.Ending2,
		a.Usage1=b.MeterUsage1*b.MeterFactor, a.Usage2=b.MeterUsage2*b.MeterFactor, a.TotalAmount=b.TotalAmount, 
		a.MeterUsage1=b.MeterUsage1, a.MeterUsage2=b.MeterUsage2, a.FeeMeter=b.FeeMeter, a.FeeUsage1=b.FeeUsage1, a.FeeUsage2=b.FeeUsage2,
		a.FeeBPJU=b.FeeBPJU, a.FeeAdmin=b.FeeAdmin, a.BillNo=b.BillNo, a.ARBillNo=b.ARBillNo, a.IsConsumption=1, a.PrintCode=b.PrintCode, a.[Status]=b.[Status], a.SendNo=ISNULL(b.SendNo,'') 
		FROM #tmpConsumption_ELC A JOIN UTL_T_ELC_Consumption B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo AND a.Period=b.Period AND (@ARBillNo='' OR b.ARBillNo=@ARBillNo)
		UPDATE A SET A.TotalPrevious=b.TotalAmount, A.Usage1Previous=B.MeterUsage1*B.MeterFactor, A.Usage2Previous=B.MeterUsage2*B.MeterFactor
		FROM #tmpConsumption_ELC A JOIN UTL_T_ELC_Consumption B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo AND b.Period=DATEADD(day,-1,DATEADD(MONTH,-1,DATEADD(DAY,1,@v_Period)))
		UPDATE A SET A.Avg3Months=b.TotalAmount, a.Usage1Avg3Months=b.Usage1, a.Usage2Avg3Months=b.Usage2
		FROM #tmpConsumption_ELC A JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount, AVG(utec.MeterUsage1*utec.MeterFactor) Usage1, AVG(utec.MeterUsage2*utec.MeterFactor) Usage2
			FROM UTL_T_ELC_Consumption AS utec
			WHERE utec.Period>=DATEADD(day,-1,DATEADD(MONTH,-2,DATEADD(DAY,1,@v_Period)))
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo 
		UPDATE A SET A.Avg1Year=b.TotalAmount, a.Usage1Avg1Year=b.Usage1, a.Usage2Avg1Year=b.Usage2
		FROM #tmpConsumption_ELC A JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount, AVG(utec.MeterUsage1*utec.MeterFactor) Usage1, AVG(utec.MeterUsage2*utec.MeterFactor) Usage2
			FROM UTL_T_ELC_Consumption AS utec
			WHERE utec.Period>=DATEADD(day,-1,DATEADD(MONTH,-11, DATEADD(DAY,1,@v_Period)))
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo 
		SET @v_Period=DATEADD(DAY, -1, DATEADD(MONTH, DATEDIFF(MONTH, 0, DATEADD(MONTH, 1, @v_period)) + 1, 0))
	END	
	UPDATE A SET a.InvoiceNo=dd.InvoiceNo
	FROM #tmpConsumption_ELC A JOIN AR_T_D_Billing dd JOIN AR_T_H_Billing hh ON hh.KeyHD = dd.KeyHD
	ON a.CompanyID=hh.CompanyID AND a.LocationID=hh.LocationID AND a.ARBillNo=hh.BillNo AND dd.IncomeCode='elc' AND hh.Flag=''
	
	SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, c.TenantName, c.TradeName, a.RateGroup, a.Wattage, a.MeterFactor,
	a.Beginning1, a.Beginning2, a.Ending1, a.Ending2, a.Usage1, a.Usage2, a.TotalAmount, a.MeterUsage1, a.MeterUsage2, 
	a.FeeMeter, a.FeeUsage1, a.FeeUsage2, a.FeeBPJU, a.FeeAdmin, a.TotalPrevious, a.Usage1Previous, a.Usage2Previous,
	a.Avg3Months, a.Usage1Avg3Months, a.Usage2Avg3Months, a.Avg1Year, a.Usage1Avg1Year, a.Usage2Avg1Year,
	a.SeqNo, a.BillNo, a.ARBillNo, 
	CASE WHEN a.totalprevious=0 THEN 0 ELSE ((a.totalamount-a.totalprevious)/a.totalprevious)*100 END [%Indicator],
	[Floor]=ISNULL((SELECT tmhs.[Floor] FROM THD_M_H_Suite tmhs WHERE tmhs.CompanyID=a.CompanyID AND tmhs.LocationID=a.LocationID AND tmhs.SuiteNo=a.SuiteNo ),''),
	ParamReport1=CASE WHEN @PeriodFrom=@PeriodThru THEN 'AS OF : '+CONVERT(VARCHAR(11), @PeriodFrom, 106) ELSE 'PERIOD : '+CONVERT(VARCHAR(11), @PeriodFrom, 106) + ' - ' + CONVERT(VARCHAR(11), @PeriodThru, 106) END,
	ParamReport2='Meter No. : '+CASE WHEN @MeterNoFrom<>'' AND @MeterNoThru<>'' THEN @MeterNoFrom + ' - ' + @MeterNoThru ELSE 'ALL' END,   
	ParamReport3='Tenant ID : '+CASE WHEN @TenantIDFrom<>'' AND @TenantIDThru<>'' THEN @TenantIDFrom + ' - ' + @TenantIDThru ELSE 'ALL' END,
	ParamReport4='('+CASE @ReportOptions WHEN 1 THEN 'ALL DATA' 
										 WHEN 2 THEN 'NOT ENTRIED CONSUMPTION' 
										 WHEN 3 THEN 'ZERO CONSUMPTION' 
										 WHEN 4 THEN 'NOT PRINTED BILLING FORM'
										 WHEN 5 THEN 'NOT SEND BILLING'
										 ELSE '' END +')',
	swc.CompanyName, @IncomeCode IncomeCode, @V_PreparedBy PreparedBy, @V_AcknowledgedBy AcknowledgedBy, @V_ApprovedBy ApprovedBy, @PercentageIndicator PercentageIndicator, 
	ISNULL((SELECT UserID FROM SysWebUser WHERE employeeid=@UpdateUser),@UpdateUser) UpdateUser, a.InvoiceNo, PipeSize=0
	INTO #TampReportELC
	FROM #tmpConsumption_ELC a 
	JOIN SysWebCompany AS swc ON swc.CompanyID=a.CompanyID
	JOIN THD_M_GeneralInformation c ON a.CompanyID=c.companyid AND a.LocationID=c.locationid AND a.TenantID=c.tenantid
	WHERE (@SendNo='' OR (a.SendNo=@SendNo))
	AND ((@ReportOptions=1) OR (@ReportOptions=2 AND a.IsConsumption=0) 
		OR (@ReportOptions=3 AND a.IsConsumption=1 AND a.Beginning1=a.Ending1 AND a.Beginning2=a.Ending2)
		OR (@ReportOptions=4 AND a.IsConsumption=1 AND a.PrintCode=0)
		OR (@ReportOptions=5 AND a.PrintCode=1 AND a.[Status]=0)
		OR (@ReportOptions IN (6,7) AND a.IsConsumption=1))
	
	/*
	SELECT a.*, CASE WHEN a.totalprevious=0 THEN 0 ELSE ((a.totalamount-a.totalprevious)/a.totalprevious)*100 END [%Indicator], tmhs.[Floor],
	ParamReport1='AS OF : '+CONVERT(VARCHAR(11), @Period, 106),
	ParamReport2='Meter No. : '+CASE WHEN @MeterNoFrom<>'' AND @MeterNoThru<>'' THEN @MeterNoFrom + ' - ' + @MeterNoThru ELSE 'ALL' END,   
	ParamReport3='Tenant ID : '+CASE WHEN @TenantIDFrom<>'' AND @TenantIDThru<>'' THEN @TenantIDFrom + ' - ' + @TenantIDThru ELSE 'ALL' END,
	ParamReport4='('+CASE @ReportOptions WHEN 1 THEN 'ALL DATA' 
										 WHEN 2 THEN 'NOT ENTRIED CONSUMPTION' 
										 WHEN 3 THEN 'ZERO CONSUMPTION' 
										 WHEN 4 THEN 'NOT PRINTED BILLING FORM'
										 WHEN 5 THEN 'NOT SEND BILLING'
										 ELSE '' END +')',
	swc.CompanyName, @IncomeCode IncomeCode, @V_PreparedBy PreparedBy, @V_AcknowledgedBy AcknowledgedBy, @V_ApprovedBy ApprovedBy
	INTO #TampReportELC
	FROM
	(
		SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, c.TenantName, c.TradeName, a.RateGroup, a.Wattage, a.MeterFactor,
		Beginning1=ISNULL(b.Beginning1, a.Beginning1), Beginning2=ISNULL(b.Beginning2, a.Beginning2), 
		Ending1=ISNULL(b.Ending1, a.Beginning1), Ending2=ISNULL(b.Ending2,a.Beginning2), 
		Usage1=ISNULL(b.MeterUsage1*b.MeterFactor,0), Usage2=ISNULL(b.MeterUsage2*b.MeterFactor,0),
		TotalAmount=ISNULL(b.TotalAmount,0), MeterUsage1=ISNULL(b.MeterUsage1,0), MeterUsage2=ISNULL(b.MeterUsage2,0), FeeMeter=ISNULL(b.FeeMeter,0),
		FeeUsage1=ISNULL(b.FeeUsage1,0), FeeUsage2=ISNULL(b.FeeUsage2,0), FeeBPJU=ISNULL(b.FeeBPJU,0), FeeAdmin=ISNULL(b.FeeAdmin,0),
		TotalPrevious=ISNULL(b1.totalamount,0),
		Usage1Previous=ISNULL(b1.MeterUsage1*b1.MeterFactor,0), Usage2Previous=ISNULL(b1.MeterUsage2*b1.MeterFactor,0),
		Avg3Months=b2.TotalAmount, Usage1Avg3Months=b2.Usage1, Usage2Avg3Months=b2.Usage2,
		Avg1Year=b3.TotalAmount, Usage1Avg1Year=b3.Usage1, Usage2Avg1Year=b3.Usage2,
		SeqNo=ROW_NUMBER() OVER (PARTITION BY a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo ORDER BY a.EndDate DESC),
		ISNULL(b.BillNo,'') BillNo, ISNULL(b.ARBillNo,'') ARBillNo
		FROM UTL_M_ELC_Meter a INNER JOIN (AR_M_H_Group AS amhg INNER JOIN AR_M_D_Group AS amdg ON amdg.KeyHD=amhg.KeyHD) ON a.CompanyID=amhg.companyid AND a.LocationID=amhg.locationid AND a.TenantID=amdg.tenantid
		INNER JOIN THD_M_GeneralInformation c ON a.CompanyID=c.companyid AND a.LocationID=c.locationid AND a.TenantID=c.tenantid
		LEFT JOIN UTL_T_ELC_Consumption b ON a.CompanyID=b.CompanyID AND a.LocationID=b.LocationID AND a.MeterNo=b.MeterNo AND b.Period=@Period AND a.TenantID=b.TenantID AND a.SuiteNo=b.SuiteNo
		LEFT JOIN (UTL_T_ELC_Consumption b1 INNER JOIN (AR_M_H_Group AS amhg1 INNER JOIN AR_M_D_Group AS amdg1 ON amdg1.KeyHD=amhg1.KeyHD) ON b1.CompanyID=amhg1.companyid AND b1.LocationID=amhg1.locationid AND b1.TenantID=amdg1.tenantid) ON a.CompanyID=b1.CompanyID AND a.LocationID=b1.LocationID AND a.MeterNo=b1.MeterNo AND b1.Period=@LastPeriod AND a.TenantID=b1.tenantid --AND a.SuiteNo=b1.suiteno
		LEFT JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount, AVG(utec.MeterUsage1*utec.MeterFactor) Usage1, AVG(utec.MeterUsage2*utec.MeterFactor) Usage2
			FROM UTL_T_ELC_Consumption AS utec
			WHERE utec.Period>=@StartPeriod3Months
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) b2 ON b2.MeterNo=a.MeterNo AND b2.CompanyID=a.CompanyID AND b2.LocationID=a.LocationID
		LEFT JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount, AVG(utec.MeterUsage1*utec.MeterFactor) Usage1, AVG(utec.MeterUsage2*utec.MeterFactor) Usage2
			FROM UTL_T_ELC_Consumption AS utec
			WHERE utec.Period>=@StartPeriod1Year
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) b3 ON b3.MeterNo=a.MeterNo AND b3.CompanyID=a.CompanyID AND b3.LocationID=a.LocationID
	
		WHERE a.TenantID BETWEEN CASE WHEN @TenantIDFrom='' THEN a.TenantID ELSE @TenantIDFrom END AND CASE WHEN @TenantIDThru='' THEN a.TenantID ELSE @TenantIDThru END 
		AND a.MeterNo BETWEEN CASE WHEN @MeterNoFrom='' THEN a.MeterNo ELSE @MeterNoFrom END AND CASE WHEN @MeterNoThru='' THEN a.MeterNo ELSE @MeterNoThru END 
		AND ((@ReportOptions=1) OR (@ReportOptions=2 AND b.MeterNo IS NULL) OR (@ReportOptions=3 AND NOT b.MeterNo IS NULL AND a.Beginning1=b.Ending1 AND a.Beginning2=b.Ending2)
			OR (@ReportOptions=4 AND NOT b.MeterNo IS NULL AND b.PrintCode=0)
			OR (@ReportOptions=5 AND b.PrintCode=1 AND b.[Status]=0)
			OR (@ReportOptions IN (6,7) AND NOT b.MeterNo IS NULL))
		AND a.CompanyID=@CompanyID AND a.LocationID=@LocationID
		AND ((a.EndDate='' AND @Period=@ActivePeriod) OR 
			(@Period<@ActivePeriod AND (a.EndDate='' OR CONVERT(VARCHAR(6),a.EndDate,112)>=CONVERT(VARCHAR(6),@Period,112)))
		)
		AND (@SendNo='' OR (b.SendNo=@SendNo))
	
	) a  
	LEFT JOIN THD_M_H_Suite AS tmhs ON a.CompanyID=tmhs.CompanyID AND a.LocationID=tmhs.LocationID AND a.SuiteNo=tmhs.SuiteNo
	INNER JOIN SysWebCompany AS swc ON swc.CompanyID=a.CompanyID
	WHERE a.SeqNo=1*/
	IF @ReportOptions=7
		SELECT CompanyID, LocationID, CompanyName, TenantID, TenantName, IncomeCode, SUM(TotalAmount) TotalAmount, ParamReport1, ISNULL(BillNo,'') BillNo
		FROM #TampReportELC
		GROUP BY CompanyID, LocationID, CompanyName, TenantID, TenantName, IncomeCode, ParamReport1, ISNULL(BillNo,'')
		ORDER BY tenantid
	ELSE
		SELECT * 
		,Nomor=ROW_NUMBER() OVER (ORDER BY tenantid,meterno)
		FROM #TampReportELC
		ORDER BY meterno

	DROP TABLE #TampReportELC
	DROP TABLE #tmpConsumption_ELC
END

IF @IncomeCode='AIR'
BEGIN
	CREATE TABLE #tmpConsumption_AIR
	(CompanyID VARCHAR(10), LocationID VARCHAR(3), TenantID VARCHAR(10), SuiteNo VARCHAR(10), MeterNo VARCHAR(50), RateGroup VARCHAR(20), 
	PipeSize MONEY, MeterFactor MONEY, Beginning MONEY, Ending MONEY, 
	TotalAmount MONEY, FeeMeter MONEY, FeeMaintenance MONEY, FeeUsage1 MONEY, FeeUsage2 MONEY,  
	FeeAdmin MONEY, MeterUsage MONEY, Usage MONEY, TotalPrevious MONEY, SeqNo INT, 
	Avg3Months MONEY, Avg1Year MONEY, BillNo VARCHAR(10), ARBillNo VARCHAR(10), [Period] SMALLDATETIME, 
	IsConsumption BIT, PrintCode TINYINT, [Status] TINYINT, SendNo VARCHAR(10), InvoiceNo VARCHAR(10))
	 
	WHILE @v_Period<=@PeriodThru
	BEGIN
		INSERT #tmpConsumption_AIR
		SELECT * FROM
		(
		SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, a.RateGroup, a.PipeSize, a.MeterFactor,
		a.Beginning, a.Beginning Ending, TotalAmount=CAST(0 AS MONEY), FeeMeter=CAST(0 AS MONEY), FeeMaintenance=CAST(0 AS MONEY),
		FeeUsage1=CAST(0 AS MONEY), FeeUsage2=CAST(0 AS MONEY), FeeAdmin=CAST(0 AS MONEY), MeterUsage=CAST(0 AS MONEY), Usage=CAST(0 AS MONEY),
		TotalPrevious=CAST(0 AS MONEY), 
		SeqNo=ROW_NUMBER() OVER (PARTITION BY a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo ORDER BY a.EndDate DESC),
		Avg3Months=CAST(0 AS MONEY), Avg1Year=CAST(0 AS MONEY), 
		BillNo=CAST('' AS VARCHAR(10)), ARBillNo=CAST('' AS VARCHAR(10)), @v_Period [Period],
		0 IsConsumption, 0 PrintCode, 0 [Status], '' SendNo, '' InvoiceNo
		FROM UTL_M_WTR_Meter a 
		WHERE a.TenantID BETWEEN CASE WHEN @TenantIDFrom='' THEN a.TenantID ELSE @TenantIDFrom END AND CASE WHEN @TenantIDThru='' THEN a.TenantID ELSE @TenantIDThru END 
		AND a.MeterNo BETWEEN CASE WHEN @MeterNoFrom='' THEN a.MeterNo ELSE @MeterNoFrom END AND CASE WHEN @MeterNoThru='' THEN a.MeterNo ELSE @MeterNoThru END 
		AND a.CompanyID=@CompanyID AND a.LocationID=@LocationID
		AND a.StartDate<=@v_Period
		AND ((a.EndDate='' AND @v_Period=@ActivePeriod) OR 
			(@v_Period<@ActivePeriod AND (a.EndDate='' OR CONVERT(VARCHAR(6),a.EndDate,112)>=CONVERT(VARCHAR(6),@v_Period,112)))
		)
		) a WHERE a.SeqNo=1
		UPDATE A SET a.Beginning=b.Beginning, a.Ending=b.Ending, a.MeterUsage=b.MeterUsage, a.Usage=b.MeterUsage*b.MeterFactor, 
		a.TotalAmount=b.TotalAmount, a.FeeMeter=b.FeeMeter, a.FeeUsage1=b.FeeUsage1, a.FeeUsage2=b.FeeUsage2, a.FeeMaintenance=b.FeeMaintenance,
		a.FeeAdmin=b.FeeAdmin, a.BillNo=b.BillNo, a.ARBillNo=b.ARBillNo, a.IsConsumption=1, a.PrintCode=b.PrintCode, a.[Status]=b.[Status], a.SendNo=ISNULL(b.SendNo,'') 
		FROM #tmpConsumption_AIR A JOIN UTL_T_WTR_Consumption B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo AND a.Period=b.Period AND (@ARBillNo='' OR b.ARBillNo=@ARBillNo)
		UPDATE A SET A.TotalPrevious=b.TotalAmount
		FROM #tmpConsumption_AIR A JOIN UTL_T_WTR_Consumption B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo AND b.Period=DATEADD(day,-1,DATEADD(MONTH,-1,DATEADD(DAY,1,@v_Period)))
		UPDATE A SET A.Avg3Months=b.TotalAmount
		FROM #tmpConsumption_AIR A JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount
			FROM UTL_T_WTR_Consumption AS utec
			WHERE utec.Period>=DATEADD(day,-1,DATEADD(MONTH,-2,DATEADD(DAY,1,@v_Period)))
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo 
		UPDATE A SET A.Avg1Year=b.TotalAmount
		FROM #tmpConsumption_AIR A JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount
			FROM UTL_T_WTR_Consumption AS utec
			WHERE utec.Period>=DATEADD(day,-1,DATEADD(MONTH,-11, DATEADD(DAY,1,@v_Period)))
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo 
		
		SET @v_Period=DATEADD(DAY, -1, DATEADD(MONTH, DATEDIFF(MONTH, 0, DATEADD(MONTH, 1, @v_period)) + 1, 0))
	END
	UPDATE A SET a.InvoiceNo=dd.InvoiceNo
	FROM #tmpConsumption_AIR A JOIN AR_T_D_Billing dd JOIN AR_T_H_Billing hh ON hh.KeyHD = dd.KeyHD
	ON a.CompanyID=hh.CompanyID AND a.LocationID=hh.LocationID AND a.ARBillNo=hh.BillNo AND dd.IncomeCode='air' AND hh.Flag=''
	SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, c.TenantName, c.TradeName, a.RateGroup, a.PipeSize, a.MeterFactor,
	a.Beginning, a.Ending, a.TotalAmount, a.FeeMeter, a.FeeMaintenance,
	a.FeeUsage1, a.FeeUsage2, a.FeeAdmin, a.MeterUsage,a.Usage,
	a.TotalPrevious,
	a.SeqNo,a.Avg3Months,a.Avg1Year, a.BillNo, a.ARBillNo, 
	CASE WHEN a.totalprevious=0 THEN 0 ELSE ((a.totalamount-a.totalprevious)/a.totalprevious)*100 END [%Indicator], 
	[Floor]=ISNULL((SELECT tmhs.[Floor] FROM THD_M_H_Suite tmhs WHERE tmhs.CompanyID=a.CompanyID AND tmhs.LocationID=a.LocationID AND tmhs.SuiteNo=a.SuiteNo ),''),
	ParamReport1=CASE WHEN @PeriodFrom=@PeriodThru THEN 'AS OF : '+CONVERT(VARCHAR(11), @PeriodFrom, 106) ELSE 'PERIOD : '+CONVERT(VARCHAR(11), @PeriodFrom, 106) + ' - ' + CONVERT(VARCHAR(11), @PeriodThru, 106) END,
	ParamReport2='Meter No. : '+CASE WHEN @MeterNoFrom<>'' AND @MeterNoThru<>'' THEN @MeterNoFrom + ' - ' + @MeterNoThru ELSE 'ALL' END,   
	ParamReport3='Tenant ID : '+CASE WHEN @TenantIDFrom<>'' AND @TenantIDThru<>'' THEN @TenantIDFrom + ' - ' + @TenantIDThru ELSE 'ALL' END,
	ParamReport4='('+CASE @ReportOptions WHEN 1 THEN 'ALL DATA' 
										 WHEN 2 THEN 'NOT ENTRIED CONSUMPTION' 
										 WHEN 3 THEN 'ZERO CONSUMPTION' 
										 WHEN 4 THEN 'NOT PRINTED BILLING FORM'
										 ELSE '' END +')',
	swc.CompanyName, @IncomeCode IncomeCode, @V_PreparedBy PreparedBy, @V_AcknowledgedBy AcknowledgedBy, @V_ApprovedBy ApprovedBy, @PercentageIndicator PercentageIndicator, 
	ISNULL((SELECT UserID FROM SysWebUser WHERE employeeid=@UpdateUser),@UpdateUser) UpdateUser, a.InvoiceNo, Wattage=0, Beginning1=a.Beginning, Ending1=a.Ending, Usage1=a.Usage, Beginning2=0, Ending2=0, Usage2=0
	INTO #TampReportAIR
	FROM #tmpConsumption_AIR a 
	JOIN SysWebCompany AS swc ON swc.CompanyID=a.CompanyID
	JOIN THD_M_GeneralInformation c ON a.CompanyID=c.companyid AND a.LocationID=c.locationid AND a.TenantID=c.tenantid
	WHERE (@SendNo='' OR (a.SendNo=@SendNo))
	AND ((@ReportOptions=1) OR (@ReportOptions=2 AND a.IsConsumption=0) 
		OR (@ReportOptions=3 AND a.IsConsumption=1 AND a.Beginning=a.Ending)
		OR (@ReportOptions=4 AND a.IsConsumption=1 AND a.PrintCode=0)
		OR (@ReportOptions=5 AND a.PrintCode=1 AND a.[Status]=0)
		OR (@ReportOptions IN (6,7) AND a.IsConsumption=1))


	/*
	SELECT a.*, CASE WHEN a.totalprevious=0 THEN 0 ELSE ((a.totalamount-a.totalprevious)/a.totalprevious)*100 END [%Indicator], tmhs.[Floor],
	ParamReport1='AS OF : '+CONVERT(VARCHAR(11), @Period, 106),
	ParamReport2='Meter No. : '+CASE WHEN @MeterNoFrom<>'' AND @MeterNoThru<>'' THEN @MeterNoFrom + ' - ' + @MeterNoThru ELSE 'ALL' END,   
	ParamReport3='Tenant ID : '+CASE WHEN @TenantIDFrom<>'' AND @TenantIDThru<>'' THEN @TenantIDFrom + ' - ' + @TenantIDThru ELSE 'ALL' END,
	ParamReport4='('+CASE @ReportOptions WHEN 1 THEN 'ALL DATA' 
										 WHEN 2 THEN 'NOT ENTRIED CONSUMPTION' 
										 WHEN 3 THEN 'ZERO CONSUMPTION' 
										 WHEN 4 THEN 'NOT PRINTED BILLING FORM'
										 ELSE '' END +')',
	swc.CompanyName, @IncomeCode IncomeCode, @V_PreparedBy PreparedBy, @V_AcknowledgedBy AcknowledgedBy, @V_ApprovedBy ApprovedBy
	INTO #TampReportAIR
	FROM
	(
	SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, c.TenantName, c.TradeName, a.RateGroup, a.PipeSize, a.MeterFactor,
	Beginning=ISNULL(b.Beginning, a.Beginning), Ending=ISNULL(b.Ending, a.Beginning), 
	TotalAmount=ISNULL(b.TotalAmount,0), FeeMeter=ISNULL(b.FeeMeter,0), FeeMaintenance=ISNULL(b.FeeMaintenance,0),
	FeeUsage1=ISNULL(b.FeeUsage1,0), FeeUsage2=ISNULL(b.FeeUsage2,0), FeeAdmin=ISNULL(b.FeeAdmin,0),
	MeterUsage=ISNULL(b.MeterUsage,0),Usage=ISNULL(b.MeterUsage,0)*a.MeterFactor,
	TotalPrevious=ISNULL(b1.totalamount,0),
	SeqNo=ROW_NUMBER() OVER (PARTITION BY a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo ORDER BY a.EndDate DESC),
	ISNULL((SELECT AVG(b2.TotalAmount)
	 FROM UTL_T_WTR_Consumption b2 INNER JOIN (AR_M_H_Group AS amhg2 INNER JOIN AR_M_D_Group AS amdg2 ON amdg2.KeyHD=amhg2.KeyHD) 
	 ON b2.CompanyID=amhg2.companyid AND b2.LocationID=amhg2.locationid AND b2.TenantID=amdg2.tenantid 
	 WHERE b2.CompanyID=a.CompanyID AND a.LocationID=b2.LocationID AND a.MeterNo=b2.MeterNo AND b2.Period>=@StartPeriod3Months 
	 AND a.TenantID=b2.tenantid),0) Avg3Months, 
	ISNULL((SELECT AVG(b2.TotalAmount) 
	 FROM UTL_T_WTR_Consumption b2 INNER JOIN (AR_M_H_Group AS amhg2 INNER JOIN AR_M_D_Group AS amdg2 ON amdg2.KeyHD=amhg2.KeyHD) 
	 ON b2.CompanyID=amhg2.companyid AND b2.LocationID=amhg2.locationid AND b2.TenantID=amdg2.tenantid 
	 WHERE b2.CompanyID=a.CompanyID AND a.LocationID=b2.LocationID AND a.MeterNo=b2.MeterNo AND b2.Period>=@StartPeriod1Year 
	 AND a.TenantID=b2.tenantid),0) Avg1Year,
	 ISNULL(b.BillNo,'') BillNo, ISNULL(b.ARBillNo,'') ARBillNo
	FROM UTL_M_WTR_Meter a INNER JOIN (AR_M_H_Group AS amhg INNER JOIN AR_M_D_Group AS amdg ON amdg.KeyHD=amhg.KeyHD) ON a.CompanyID=amhg.companyid AND a.LocationID=amhg.locationid AND a.TenantID=amdg.tenantid
	INNER JOIN THD_M_GeneralInformation c ON a.CompanyID=c.companyid AND a.LocationID=c.locationid AND a.TenantID=c.tenantid
	LEFT JOIN UTL_T_WTR_Consumption b ON a.CompanyID=b.CompanyID AND a.LocationID=b.LocationID AND a.MeterNo=b.MeterNo AND b.Period=@Period AND a.TenantID=b.TenantID AND a.SuiteNo=b.SuiteNo 
	LEFT JOIN (UTL_T_WTR_Consumption b1 INNER JOIN (AR_M_H_Group AS amhg1 INNER JOIN AR_M_D_Group AS amdg1 ON amdg1.KeyHD=amhg1.KeyHD) ON b1.CompanyID=amhg1.companyid AND b1.LocationID=amhg1.locationid AND b1.TenantID=amdg1.tenantid) ON a.CompanyID=b1.CompanyID AND a.LocationID=b1.LocationID AND a.MeterNo=b1.MeterNo AND b1.Period=@LastPeriod AND a.TenantID=b1.tenantid --AND a.SuiteNo=b1.suiteno
	WHERE a.TenantID BETWEEN CASE WHEN @TenantIDFrom='' THEN a.TenantID ELSE @TenantIDFrom END AND CASE WHEN @TenantIDThru='' THEN a.TenantID ELSE @TenantIDThru END 
	AND a.MeterNo BETWEEN CASE WHEN @MeterNoFrom='' THEN a.MeterNo ELSE @MeterNoFrom END AND CASE WHEN @MeterNoThru='' THEN a.MeterNo ELSE @MeterNoThru END 
	AND (@ReportOptions=1 OR (@ReportOptions=2 AND b.MeterNo IS NULL) OR (@ReportOptions=3 AND NOT b.MeterNo IS NULL AND a.Beginning=b.Ending)
		OR (@ReportOptions=4 AND NOT b.MeterNo IS NULL AND b.PrintCode=0)
		OR (@ReportOptions=5 AND b.PrintCode=1 AND b.[Status]=0)
		OR (@ReportOptions IN (6,7) AND NOT b.MeterNo IS NULL))
	AND a.CompanyID=@CompanyID AND a.LocationID=@LocationID
	AND ((a.EndDate='' AND @Period=@ActivePeriod) OR (@Period<@ActivePeriod AND (a.EndDate='' OR CONVERT(VARCHAR(6),a.EndDate,112)>=CONVERT(VARCHAR(6),@Period,112))))
	AND (@SendNo='' OR (b.SendNo=@SendNo))
	) a
	LEFT JOIN THD_M_H_Suite AS tmhs ON a.CompanyID=tmhs.CompanyID AND a.LocationID=tmhs.LocationID AND a.SuiteNo=tmhs.SuiteNo
	INNER JOIN SysWebCompany AS swc ON swc.CompanyID=a.CompanyID
	WHERE a.SeqNo=1*/
	
	IF @ReportOptions=7
		SELECT CompanyID, LocationID, CompanyName, TenantID, TenantName, IncomeCode, SUM(TotalAmount) TotalAmount, ParamReport1, ISNULL(BillNo,'') BillNo
		FROM #TampReportAIR
		GROUP BY CompanyID, LocationID, CompanyName, TenantID, TenantName, IncomeCode, ParamReport1, ISNULL(BillNo,'')
		ORDER BY tenantid
	ELSE
		SELECT * 
		,Nomor=ROW_NUMBER() OVER (ORDER BY tenantid,meterno)
		FROM #TampReportAIR
		ORDER BY meterno

	DROP TABLE #TampReportAIR
	DROP TABLE #tmpConsumption_AIR
END
	
IF @IncomeCode='GAS'
BEGIN
	CREATE TABLE #tmpConsumption_GAS
	(CompanyID VARCHAR(10), LocationID VARCHAR(3), TenantID VARCHAR(10), SuiteNo VARCHAR(10), MeterNo VARCHAR(50), RateGroup VARCHAR(20), 
	MeterFactor MONEY, Beginning MONEY, Ending MONEY, MeterUsage MONEY, Usage MONEY, TotalAmount MONEY, TotalPrevious MONEY, SeqNo INT, 
	Avg3Months MONEY, Avg1Year MONEY, BillNo VARCHAR(10), ARBillNo VARCHAR(10), [Period] SMALLDATETIME, 
	IsConsumption BIT, PrintCode TINYINT, [Status] TINYINT, SendNo VARCHAR(10), InvoiceNo VARCHAR(10))
	 
	WHILE @v_Period<=@PeriodThru
	BEGIN
		INSERT #tmpConsumption_GAS
		SELECT * FROM
		(
		SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, a.RateGroup, a.MeterFactor,
		a.Beginning, a.Beginning Ending, MeterUsage=CAST(0 AS MONEY), Usage=CAST(0 AS MONEY), TotalAmount=CAST(0 AS MONEY), 
		TotalPrevious=CAST(0 AS MONEY), 
		SeqNo=ROW_NUMBER() OVER (PARTITION BY a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo ORDER BY a.EndDate DESC),
		Avg3Months=CAST(0 AS MONEY), Avg1Year=CAST(0 AS MONEY), 
		BillNo=CAST('' AS VARCHAR(10)), ARBillNo=CAST('' AS VARCHAR(10)), @v_Period [Period],
		0 IsConsumption, 0 PrintCode, 0 [Status], '' SendNo, '' InvoiceNo
		FROM UTL_M_GAS_Meter a 
		WHERE a.TenantID BETWEEN CASE WHEN @TenantIDFrom='' THEN a.TenantID ELSE @TenantIDFrom END AND CASE WHEN @TenantIDThru='' THEN a.TenantID ELSE @TenantIDThru END 
		AND a.MeterNo BETWEEN CASE WHEN @MeterNoFrom='' THEN a.MeterNo ELSE @MeterNoFrom END AND CASE WHEN @MeterNoThru='' THEN a.MeterNo ELSE @MeterNoThru END 
		AND a.CompanyID=@CompanyID AND a.LocationID=@LocationID
		AND a.StartDate<=@v_Period		
		AND ((a.EndDate='' AND @v_Period=@ActivePeriod) OR 
			(@v_Period<@ActivePeriod AND (a.EndDate='' OR CONVERT(VARCHAR(6),a.EndDate,112)>=CONVERT(VARCHAR(6),@v_Period,112)))
		)
		) a WHERE a.SeqNo=1
		UPDATE A SET a.Beginning=b.Beginning, a.Ending=b.Ending, a.MeterUsage=b.MeterUsage, a.Usage=b.MeterUsage*b.MeterFactor, 
		a.TotalAmount=b.TotalAmount, a.BillNo=b.BillNo, a.ARBillNo=b.ARBillNo, a.IsConsumption=1, a.PrintCode=b.PrintCode, a.[Status]=b.[Status], a.SendNo=ISNULL(b.SendNo,'') 
		FROM #tmpConsumption_GAS A JOIN UTL_T_GAS_Consumption B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo AND a.Period=b.Period AND (@ARBillNo='' OR b.ARBillNo=@ARBillNo)
		UPDATE A SET A.TotalPrevious=b.TotalAmount
		FROM #tmpConsumption_GAS A JOIN UTL_T_GAS_Consumption B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo AND b.Period=DATEADD(day,-1,DATEADD(MONTH,-1,DATEADD(DAY,1,@v_Period)))
		UPDATE A SET A.Avg3Months=b.TotalAmount
		FROM #tmpConsumption_GAS A JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount
			FROM UTL_T_GAS_Consumption AS utec
			WHERE utec.Period>=DATEADD(day,-1,DATEADD(MONTH,-2,DATEADD(DAY,1,@v_Period)))
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo 
		UPDATE A SET A.Avg1Year=b.TotalAmount
		FROM #tmpConsumption_GAS A JOIN
		(
			SELECT utec.CompanyID, utec.LocationID, utec.MeterNo, AVG(utec.TotalAmount) TotalAmount
			FROM UTL_T_GAS_Consumption AS utec
			WHERE utec.Period>=DATEADD(day,-1,DATEADD(MONTH,-11, DATEADD(DAY,1,@v_Period)))
			GROUP BY utec.CompanyID, utec.LocationID, utec.MeterNo
		) B ON B.CompanyID = A.CompanyID AND B.LocationID = A.LocationID AND B.MeterNo = A.MeterNo 
		
		SET @v_Period=DATEADD(DAY, -1, DATEADD(MONTH, DATEDIFF(MONTH, 0, DATEADD(MONTH, 1, @v_period)) + 1, 0))
	END
	
	UPDATE A SET a.InvoiceNo=dd.InvoiceNo
	FROM #tmpConsumption_GAS A JOIN AR_T_D_Billing dd JOIN AR_T_H_Billing hh ON hh.KeyHD = dd.KeyHD
	ON a.CompanyID=hh.CompanyID AND a.LocationID=hh.LocationID AND a.ARBillNo=hh.BillNo AND dd.IncomeCode='gas' AND hh.Flag=''
	
	SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, c.TenantName, c.TradeName, a.RateGroup, a.MeterFactor,
	a.Beginning, a.Ending, a.MeterUsage,a.Usage,a.TotalAmount, a.TotalPrevious, a.SeqNo,
	a.Avg3Months,a.Avg1Year, a.BillNo, a.ARBillNo, 
	CASE WHEN a.totalprevious=0 THEN 0 ELSE ((a.totalamount-a.totalprevious)/a.totalprevious)*100 END [%Indicator], 
	[Floor]=ISNULL((SELECT tmhs.[Floor] FROM THD_M_H_Suite tmhs WHERE tmhs.CompanyID=a.CompanyID AND tmhs.LocationID=a.LocationID AND tmhs.SuiteNo=a.SuiteNo ),''),
	ParamReport1=CASE WHEN @PeriodFrom=@PeriodThru THEN 'AS OF : '+CONVERT(VARCHAR(11), @PeriodFrom, 106) ELSE 'PERIOD : '+CONVERT(VARCHAR(11), @PeriodFrom, 106) + ' - ' + CONVERT(VARCHAR(11), @PeriodThru, 106) END,
	ParamReport2='Meter No. : '+CASE WHEN @MeterNoFrom<>'' AND @MeterNoThru<>'' THEN @MeterNoFrom + ' - ' + @MeterNoThru ELSE 'ALL' END,   
	ParamReport3='Tenant ID : '+CASE WHEN @TenantIDFrom<>'' AND @TenantIDThru<>'' THEN @TenantIDFrom + ' - ' + @TenantIDThru ELSE 'ALL' END,
	ParamReport4='('+CASE @ReportOptions WHEN 1 THEN 'ALL DATA' 
										 WHEN 2 THEN 'NOT ENTRIED CONSUMPTION' 
										 WHEN 3 THEN 'ZERO CONSUMPTION' 
										 WHEN 4 THEN 'NOT PRINTED BILLING FORM'
										 ELSE '' END +')',
	swc.CompanyName, @IncomeCode IncomeCode, @V_PreparedBy PreparedBy, @V_AcknowledgedBy AcknowledgedBy, @V_ApprovedBy ApprovedBy, @PercentageIndicator PercentageIndicator, 
	ISNULL((SELECT UserID FROM SysWebUser WHERE employeeid=@UpdateUser),@UpdateUser) UpdateUser, a.InvoiceNo, Wattage=0, PipeSize=0, Beginning1=a.Beginning, Ending1=a.Ending, Usage1=a.Usage, Beginning2=0, Ending2=0, Usage2=0
	INTO #TampReportGAS
	FROM #tmpConsumption_GAS a
	JOIN SysWebCompany AS swc ON swc.CompanyID=a.CompanyID
	JOIN THD_M_GeneralInformation c ON a.CompanyID=c.companyid AND a.LocationID=c.locationid AND a.TenantID=c.tenantid
	WHERE (@SendNo='' OR (a.SendNo=@SendNo))
	AND ((@ReportOptions=1) OR (@ReportOptions=2 AND a.IsConsumption=0) 
		OR (@ReportOptions=3 AND a.IsConsumption=1 AND a.Beginning=a.Ending)
		OR (@ReportOptions=4 AND a.IsConsumption=1 AND a.PrintCode=0)
		OR (@ReportOptions=5 AND a.PrintCode=1 AND a.[Status]=0)
		OR (@ReportOptions IN (6,7) AND a.IsConsumption=1))
		
	/*
	SELECT a.*, CASE WHEN a.totalprevious=0 THEN 0 ELSE ((a.totalamount-a.totalprevious)/a.totalprevious)*100 END [%Indicator], tmhs.[Floor],
	ParamReport1='AS OF : '+CONVERT(VARCHAR(11), @Period, 106),
	ParamReport2='Meter No. : '+CASE WHEN @MeterNoFrom<>'' AND @MeterNoThru<>'' THEN @MeterNoFrom + ' - ' + @MeterNoThru ELSE 'ALL' END,   
	ParamReport3='Tenant ID : '+CASE WHEN @TenantIDFrom<>'' AND @TenantIDThru<>'' THEN @TenantIDFrom + ' - ' + @TenantIDThru ELSE 'ALL' END,
	ParamReport4='('+CASE @ReportOptions WHEN 1 THEN 'ALL DATA' 
										 WHEN 2 THEN 'NOT ENTRIED CONSUMPTION' 
										 WHEN 3 THEN 'ZERO CONSUMPTION' 
										 WHEN 4 THEN 'NOT PRINTED BILLING FORM'
										 ELSE '' END +')',
	swc.CompanyName, @IncomeCode IncomeCode, @V_PreparedBy PreparedBy, @V_AcknowledgedBy AcknowledgedBy, @V_ApprovedBy ApprovedBy
	INTO #TampReportGAS
	FROM
	(
	SELECT a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo, c.TenantName, c.TradeName, a.RateGroup, a.MeterFactor,
	Beginning=ISNULL(b.Beginning, a.Beginning), Ending=ISNULL(b.Ending, a.Beginning), MeterUsage=ISNULL(b.MeterUsage,0),Usage=ISNULL(b.MeterUsage,0)*a.MeterFactor, 
	TotalAmount=ISNULL(b.TotalAmount,0),  
	TotalPrevious=ISNULL(b1.totalamount,0),
	SeqNo=ROW_NUMBER() OVER (PARTITION BY a.CompanyID, a.LocationID, a.TenantID, a.SuiteNo, a.MeterNo ORDER BY a.EndDate DESC),
	ISNULL((SELECT AVG(b2.TotalAmount)
	 FROM UTL_T_GAS_Consumption b2 INNER JOIN (AR_M_H_Group AS amhg2 INNER JOIN AR_M_D_Group AS amdg2 ON amdg2.KeyHD=amhg2.KeyHD) 
	 ON b2.CompanyID=amhg2.companyid AND b2.LocationID=amhg2.locationid AND b2.TenantID=amdg2.tenantid 
	 WHERE b2.CompanyID=a.CompanyID AND a.LocationID=b2.LocationID AND a.MeterNo=b2.MeterNo AND b2.Period>=@StartPeriod3Months 
	 AND a.TenantID=b2.tenantid),0) Avg3Months, 
	ISNULL((SELECT AVG(b2.TotalAmount) 
	 FROM UTL_T_GAS_Consumption b2 INNER JOIN (AR_M_H_Group AS amhg2 INNER JOIN AR_M_D_Group AS amdg2 ON amdg2.KeyHD=amhg2.KeyHD) 
	 ON b2.CompanyID=amhg2.companyid AND b2.LocationID=amhg2.locationid AND b2.TenantID=amdg2.tenantid 
	 WHERE b2.CompanyID=a.CompanyID AND a.LocationID=b2.LocationID AND a.MeterNo=b2.MeterNo AND b2.Period>=@StartPeriod1Year 
	 AND a.TenantID=b2.tenantid),0) Avg1Year,
	 ISNULL(b.BillNo,'') BillNo, ISNULL(b.ARBillNo,'') ARBillNo
	FROM UTL_M_GAS_Meter a INNER JOIN (AR_M_H_Group AS amhg INNER JOIN AR_M_D_Group AS amdg ON amdg.KeyHD=amhg.KeyHD) ON a.CompanyID=amhg.companyid AND a.LocationID=amhg.locationid AND a.TenantID=amdg.tenantid
	INNER JOIN THD_M_GeneralInformation c ON a.CompanyID=c.companyid AND a.LocationID=c.locationid AND a.TenantID=c.tenantid 
	LEFT JOIN UTL_T_GAS_Consumption b ON a.CompanyID=b.CompanyID AND a.LocationID=b.LocationID AND a.MeterNo=b.MeterNo AND b.Period=@Period AND a.TenantID=b.TenantID AND a.SuiteNo=b.SuiteNo
	LEFT JOIN (UTL_T_GAS_Consumption b1 INNER JOIN (AR_M_H_Group AS amhg1 INNER JOIN AR_M_D_Group AS amdg1 ON amdg1.KeyHD=amhg1.KeyHD) ON b1.CompanyID=amhg1.companyid AND b1.LocationID=amhg1.locationid AND b1.TenantID=amdg1.tenantid) ON a.CompanyID=b1.CompanyID AND a.LocationID=b1.LocationID AND a.MeterNo=b1.MeterNo AND b1.Period=@LastPeriod AND a.TenantID=b1.tenantid --AND a.SuiteNo=b1.suiteno
	WHERE a.TenantID BETWEEN CASE WHEN @TenantIDFrom='' THEN a.TenantID ELSE @TenantIDFrom END AND CASE WHEN @TenantIDThru='' THEN a.TenantID ELSE @TenantIDThru END 
	AND a.MeterNo BETWEEN CASE WHEN @MeterNoFrom='' THEN a.MeterNo ELSE @MeterNoFrom END AND CASE WHEN @MeterNoThru='' THEN a.MeterNo ELSE @MeterNoThru END 
	AND (@ReportOptions=1 OR (@ReportOptions=2 AND b.MeterNo IS NULL) OR (@ReportOptions=3 AND NOT b.MeterNo IS NULL AND a.Beginning=b.Ending)
		OR (@ReportOptions=4 AND NOT b.MeterNo IS NULL AND b.PrintCode=0)
		OR (@ReportOptions=5 AND b.PrintCode=1 AND b.[Status]=0)
		OR (@ReportOptions IN (6,7) AND NOT b.MeterNo IS NULL))
	AND a.CompanyID=@CompanyID AND a.LocationID=@LocationID
	AND ((a.EndDate='' AND @Period=@ActivePeriod) OR (@Period<@ActivePeriod AND (a.EndDate='' OR CONVERT(VARCHAR(6),a.EndDate,112)>=CONVERT(VARCHAR(6),@Period,112))))
	AND (@SendNo='' OR (b.SendNo=@SendNo))
	) a
	LEFT JOIN THD_M_H_Suite AS tmhs ON a.CompanyID=tmhs.CompanyID AND a.LocationID=tmhs.LocationID AND a.SuiteNo=tmhs.SuiteNo
	INNER JOIN SysWebCompany AS swc ON swc.CompanyID=a.CompanyID
	WHERE a.SeqNo=1*/
	IF @ReportOptions=7
		SELECT CompanyID, LocationID, CompanyName, TenantID, TenantName, IncomeCode, SUM(TotalAmount) TotalAmount, ParamReport1, ISNULL(BillNo,'') BillNo
		FROM #TampReportGAS
		GROUP BY CompanyID, LocationID, CompanyName, TenantID, TenantName, IncomeCode, ParamReport1, ISNULL(BillNo,'')
		ORDER BY tenantid
	ELSE
		SELECT *
		,Nomor=ROW_NUMBER() OVER (ORDER BY tenantid,meterno) 
		FROM #TampReportGAS
		ORDER BY meterno

	DROP TABLE #TampReportGAS
	DROP TABLE #tmpConsumption_GAS
END