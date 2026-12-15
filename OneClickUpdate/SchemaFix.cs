using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace OneClickUpdate
{
    public class SchemaFix
    {
        public SchemaFix(SqlConnection Con)
        {
            string commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CountPerSession'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CountPerSession int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CashPaid'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CashPaid decimal(18,3) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'IsCountPerSession'
                                 )
                                 begin
								 alter table tbl_branches
                                 add IsCountPerSession bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'DayStartTime'
                                 )
                                 begin
								 alter table tbl_branches
                                 add DayStartTime time(7) null default ('00:00:00') ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'DayEndTime'
                                 )
                                 begin
								 alter table tbl_branches
                                 add DayEndTime time(7) null default ('23:59:59') ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowPaymentScreen'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowPaymentScreen bit null default (0) ;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowSessionTotal'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowSessionTotal bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowVisaPayment'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowVisaPayment bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowPaymentType'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowPaymentType bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[View_SoldItems]'))
                            EXEC dbo.sp_executesql @statement = N'CREATE VIEW [dbo].[View_SoldItems]
                            AS
                            SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PriceList, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                                                     CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.Quantity * - 1 ELSE dbo.tbl_sale_bill_transactions.Quantity END AS Quantity, 
                                                     CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.TotalPrice * - 1 ELSE dbo.tbl_sale_bill_transactions.TotalPrice END AS TotalPrice, dbo.tbl_SaleBills.Count, dbo.tbl_SaleBills.Client_Id, dbo.tbl_SaleBills.type, 
                                                     dbo.tbl_SaleBills.is_refund, dbo.tbl_SaleBills.Session_Id, dbo.tbl_SaleBills.User_Id, dbo.tbl_SaleBills.SalaCaptinId, dbo.tbl_SaleBills.DeliveryManId, dbo.tbl_SaleBills.BranchId, dbo.tbl_SaleBills.IsDeleted, 
                                                     dbo.tbl_SaleBills.TableId, dbo.tbl_SaleBills.DailyCount, dbo.tbl_SaleBills.YearCount, dbo.tbl_SaleBills.Is_Cash, dbo.tbl_SaleBills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                                                     dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS SoldUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit
                            FROM            dbo.tbl_product INNER JOIN
                                                     dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                                                     dbo.tbl_sale_bill_transactions ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id INNER JOIN
                                                     dbo.tbl_SaleBills ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id INNER JOIN
                                                     dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                                                     dbo.tbl_units AS tbl_units_1 ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
                            WHERE        (dbo.tbl_SaleBills.IsDeleted <> 1) OR
                                                     (dbo.tbl_SaleBills.IsDeleted IS NULL)'";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'ShowCategoryImage'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add ShowCategoryImage bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoFinishTakeaway'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoFinishTakeaway bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoFinishDelivery'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoFinishDelivery bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoPrintTakeaway'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoPrintTakeaway bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'ShowItemDiscountInSaleScreen'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add ShowItemDiscountInSaleScreen bit null default(0);
                                 end";

            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'isVisable'
                                 )
                                 begin
								 alter table tbl_categories
                                 add isVisable bit null default(1);
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[Date] [datetime] NOT NULL,
	[ManufactoringDate] [datetime] NULL,
	[EmployeeId] [nvarchar](50) NULL,
	[UserId] [nvarchar](50) NULL,
	[BranchId] [int] NULL,
    [Is_Deleted][bit] NULL,
 CONSTRAINT [PK_tbl_manufactoring] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring_produced_components](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[ManufactoringId] [nvarchar](50) NULL,
	[ComponentId] [nvarchar](50) NULL,
	[UnitId] [nvarchar](50) NULL,
	[Quantity] decimal(18,3) NULL,
 [Is_Deleted][bit] NULL,
 CONSTRAINT [PK_tbl_manufactoring_produced_components] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_manufactoring_used_components](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[ManufactoringId] [nvarchar](50) NULL,
	[ComponentId] [nvarchar](50) NULL,
	[UnitId] [nvarchar](50) NULL,
	[Quantity] decimal(18,3) NULL,
 [Is_Deleted][bit] NULL,
 CONSTRAINT [PK_tbl_manufactoring_used_components] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_branches] FOREIGN KEY([BranchId])
REFERENCES [dbo].[tbl_branches] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[tbl_employees] ([ID])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_tbl_users] FOREIGN KEY([UserId])
REFERENCES [dbo].[tbl_users] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring]'))
ALTER TABLE [dbo].[tbl_manufactoring] CHECK CONSTRAINT [FK_tbl_manufactoring_tbl_users]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_component] FOREIGN KEY([ComponentId])
REFERENCES [dbo].[tbl_component] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_manufactoring] FOREIGN KEY([ManufactoringId])
REFERENCES [dbo].[tbl_manufactoring] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_manufactoring]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_units] FOREIGN KEY([UnitId])
REFERENCES [dbo].[tbl_units] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_produced_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_produced_components] CHECK CONSTRAINT [FK_tbl_manufactoring_produced_components_tbl_units]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_component] FOREIGN KEY([ComponentId])
REFERENCES [dbo].[tbl_component] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_component]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_manufactoring] FOREIGN KEY([ManufactoringId])
REFERENCES [dbo].[tbl_manufactoring] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_manufactoring]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_manufactoring]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components]  WITH CHECK ADD  CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_units] FOREIGN KEY([UnitId])
REFERENCES [dbo].[tbl_units] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_manufactoring_used_components_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]'))
ALTER TABLE [dbo].[tbl_manufactoring_used_components] CHECK CONSTRAINT [FK_tbl_manufactoring_used_components_tbl_units]

";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]')
                                          AND name = 'CasherFinalValue'
                                 )
                                 begin
								 alter table tbl_casher_sessions
                                 add CasherFinalValue decimal(18,3) null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"update tbl_casher_sessions set CasherFinalValue=FinalBalance where CasherFinalValue is null 
								 and FinalBalance is not null";

            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ItemsMenus]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[ItemsMenus](
                            	[Id] [int] IDENTITY(1,1) NOT NULL,
                            	[Name] [nvarchar](50) NOT NULL,
                             CONSTRAINT [PK_ItemsMenus] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END
                            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'MenuId'
                                 )
                                 begin
								 alter table tbl_categories
                                 add MenuId int null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[ItemsMenus]')
                                          AND name = 'EMenuMainCategoryId'
                                 )
                                 begin
								 alter table ItemsMenus
                                 add EMenuMainCategoryId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            //commandText = @"if not exists (select * from ItemsMenus)
            //                begin
            //                insert into ItemsMenus values (N'المنيو الرئيسية', null)

            //                end 
            //                if  exists (select * from tbl_categories where MenuId is null)
            //                begin
            //                update  tbl_categories set MenuId = (select min(Id) from ItemsMenus)
            //                end";
            //ExcuteNonQuery(Con, commandText);

//             commandText = @"
//IF NOT EXISTS (SELECT * FROM ItemsMenus)
//BEGIN
//    INSERT INTO ItemsMenus (Name)
//    VALUES (N'المنيو الرئيسية')
//END

//IF EXISTS (SELECT * FROM tbl_categories WHERE MenuId IS NULL)
//BEGIN
//    UPDATE tbl_categories
//    SET MenuId = (SELECT MIN(Id) FROM ItemsMenus)
//END
//";

            ExcuteNonQuery(Con, commandText);


            commandText = @"IF  NOT EXISTS (SELECT * FROM sys.objects 
                            WHERE object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroup]') AND type in (N'U'))
                            Begin
                            CREATE TABLE [dbo].[tbl_CategoriesGroup](
								[Id] [nvarchar](50) NOT NULL,
								[Name] [nvarchar](100) NOT NULL,
								[PrinterName] [nvarchar](50) NULL,
							 CONSTRAINT [PK_tbl_CategoriesGroup] PRIMARY KEY CLUSTERED 
								(
									[Id] ASC
								)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
								) ON [PRIMARY]
                            end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  NOT EXISTS (SELECT * FROM sys.objects 
                            WHERE object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroupItem]') AND type in (N'U'))
                            Begin
                            CREATE TABLE [dbo].[tbl_CategoriesGroupItem](
								[Id] [nvarchar](50) NOT NULL,
								[GroupId] [nvarchar](50) NOT NULL,
								[CategoryId] [nvarchar](50) NOT NULL,
							 CONSTRAINT [PK_tbl_CategoriesGroupItem] PRIMARY KEY CLUSTERED 
							(
								[Id] ASC
							)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
							) ON [PRIMARY]

							ALTER TABLE [dbo].[tbl_CategoriesGroupItem]  WITH CHECK ADD  CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_categories] FOREIGN KEY([CategoryId])
							REFERENCES [dbo].[tbl_categories] ([Id])
							ALTER TABLE [dbo].[tbl_CategoriesGroupItem] CHECK CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_categories]

							ALTER TABLE [dbo].[tbl_CategoriesGroupItem]  WITH CHECK ADD  CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup] FOREIGN KEY([GroupId])
							REFERENCES [dbo].[tbl_CategoriesGroup] ([Id])
							ALTER TABLE [dbo].[tbl_CategoriesGroupItem] CHECK CONSTRAINT [FK_tbl_CategoriesGroupItem_tbl_CategoriesGroup]
							end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'parent_Id'
                                 )
                                 begin
								 alter table tbl_product
                                 add parent_Id nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'size_Id'
                                 )
                                 begin
								 alter table tbl_product
                                 add size_Id nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_sizes]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_sizes](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[SizeName] [nvarchar](50) NOT NULL,
                             CONSTRAINT [PK_tbl_sizes] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]') AND type in (N'U'))
                           BEGIN
                           CREATE TABLE [dbo].[tbl_products_parents](
                           	[Id] [nvarchar](50) NOT NULL,
                           	[Name] [nvarchar](50) NOT NULL,
                           	[CategoryId] [nvarchar](50) NULL,
                           	[IsDeleted] [bit] NULL,
                            CONSTRAINT [PK_tbl_products_parents] PRIMARY KEY CLUSTERED 
                           (
                           	[Id] ASC
                           )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                           ) ON [PRIMARY]
                           END";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_tbl_products_parents_IsDeleted]') AND type = 'D')
                            BEGIN
                            ALTER TABLE [dbo].[tbl_products_parents] ADD  CONSTRAINT [DF_tbl_products_parents_IsDeleted]  DEFAULT ((0)) FOR [IsDeleted]
                            END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
                            ALTER TABLE [dbo].[tbl_products_parents]  WITH CHECK ADD  CONSTRAINT [FK_tbl_products_parents_tbl_categories] FOREIGN KEY([CategoryId])
                            REFERENCES [dbo].[tbl_categories] ([Id])";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
                            ALTER TABLE [dbo].[tbl_products_parents] CHECK CONSTRAINT [FK_tbl_products_parents_tbl_categories]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_products_parents_tbl_categories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]'))
                            ALTER TABLE [dbo].[tbl_products_parents] CHECK CONSTRAINT [FK_tbl_products_parents_tbl_categories]";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_products_parents]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                            ALTER TABLE [dbo].[tbl_product]  WITH CHECK ADD  CONSTRAINT [FK_tbl_product_tbl_products_parents] FOREIGN KEY([parent_Id])
                            REFERENCES [dbo].[tbl_products_parents] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_products_parents]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                            ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_products_parents]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_sizes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                           ALTER TABLE [dbo].[tbl_product]  WITH CHECK ADD  CONSTRAINT [FK_tbl_product_tbl_sizes] FOREIGN KEY([size_Id])
                           REFERENCES [dbo].[tbl_sizes] ([Id])
                           
                           IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_product_tbl_sizes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_product]'))
                           ALTER TABLE [dbo].[tbl_product] CHECK CONSTRAINT [FK_tbl_product_tbl_sizes]";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'Is_Additions'
                                 )
                                 begin
								 alter table tbl_categories
                                 add Is_Additions bit  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'RelatedTransactionId'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add RelatedTransactionId nvarchar(50)  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            try
            {
                commandText = @"update A set A.UnitId=P.UnitId FROM   tbl_sale_bill_transactions A INNER JOIN
                            tbl_product P 		ON A.Product_Id=P.Id where A.UnitId is null";
                ExcuteNonQuery(Con, commandText);
            }
            catch { }
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'CountIsSessionNotTimes'
                                 )
                                 begin
								 alter table tbl_branches
                                 add CountIsSessionNotTimes bit null default (1) ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'PurchasePrice'
                                 )
                                 begin
								 alter table tbl_product
                                 add PurchasePrice decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'PurchasePrice'
                                 )
                                 begin
								 alter table tbl_component
                                 add PurchasePrice decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'PurchasePrice'
                                 )
                                 begin
								 alter table tbl_component
                                 add PurchasePrice decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'UnitCost'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add UnitCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'TotalCost'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add TotalCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"ALTER VIEW [dbo].[View_SoldItems]
AS
SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PriceList, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.Quantity * - 1 ELSE dbo.tbl_sale_bill_transactions.Quantity END AS Quantity, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.TotalPrice * - 1 ELSE dbo.tbl_sale_bill_transactions.TotalPrice END AS TotalPrice, dbo.tbl_SaleBills.Count, dbo.tbl_SaleBills.Client_Id, dbo.tbl_SaleBills.type, 
                         dbo.tbl_SaleBills.is_refund, dbo.tbl_SaleBills.Session_Id, dbo.tbl_SaleBills.User_Id, dbo.tbl_SaleBills.SalaCaptinId, dbo.tbl_SaleBills.DeliveryManId, dbo.tbl_SaleBills.BranchId, dbo.tbl_SaleBills.IsDeleted, 
                         dbo.tbl_SaleBills.TableId, dbo.tbl_SaleBills.DailyCount, dbo.tbl_SaleBills.YearCount, dbo.tbl_SaleBills.Is_Cash, dbo.tbl_SaleBills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS SoldUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit, dbo.tbl_sale_bill_transactions.TotalCost, 
                         dbo.tbl_sale_bill_transactions.UnitCost, dbo.tbl_categories.MenuId
FROM            dbo.tbl_product INNER JOIN
                         dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                         dbo.tbl_sale_bill_transactions ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id INNER JOIN
                         dbo.tbl_SaleBills ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id INNER JOIN
                         dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                         dbo.tbl_units AS tbl_units_1 ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
WHERE        (dbo.tbl_SaleBills.IsDeleted <> 1) OR
                         (dbo.tbl_SaleBills.IsDeleted IS NULL)";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (                  SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_CategoriesGroup]')
                                          AND name = 'KitchenScreenIndex'
                                 )
                                 begin
								 alter table tbl_CategoriesGroup
                                 add KitchenScreenIndex int null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"					 alter table tbl_inventory_details
                                 alter column current_balance decimal null;
                               ";
            ExcuteNonQuery(Con, commandText);
            commandText = @" alter table tbl_inventory_details
                                 alter column real_balance decimal null;

                                alter table tbl_inventory_details
                                 alter column increase decimal null;

								  alter table tbl_inventory_details
                                 alter column decrease decimal null;";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CollectedFromDeliver'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CollectedFromDeliver bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = "update tbl_SaleBills set CollectedFromDeliver =0 where CollectedFromDeliver is null";
            ExcuteNonQuery(Con, commandText);
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'KitchenDone'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add KitchenDone bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'PointsCount'
                                 )
                                 begin
								 alter table tbl_product
                                 add PointsCount int null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'PointsActive'
                                 )
                                 begin
								 alter table tbl_branches
                                 add PointsActive bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);
            commandText = @"update tbl_product set PointsCount=0 where PointsCount is null";
            ExcuteNonQuery(Con, commandText);
            
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'MinQuantity'
                                 )
                                 begin
								 alter table tbl_component
                                 add MinQuantity decimal(18, 2) null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'MinQuantity'
                                 )
                                 begin
								 alter table tbl_product
                                 add MinQuantity decimal(18, 2) null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'CaptinOrderNotRecieveBoon'
                                 )
                                 begin
								 alter table tbl_branches
                                 add CaptinOrderNotRecieveBoon bit null default(0);
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Tables]')
                                          AND name = 'Name'
                                 )
                                 begin
								 alter table tbl_Tables
                                 add Name nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TablesCategories]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[TablesCategories](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
	[IsAvailable] [bit] NULL,
	[BranchId] [int] NULL,
 CONSTRAINT [PK_TablesCategories] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TablesCategories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[TablesCategories]'))
ALTER TABLE [dbo].[TablesCategories]  WITH CHECK ADD  CONSTRAINT [FK_TablesCategories_tbl_branches] FOREIGN KEY([BranchId])
REFERENCES [dbo].[tbl_branches] ([Id])";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TablesCategories_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[TablesCategories]'))
ALTER TABLE [dbo].[TablesCategories] CHECK CONSTRAINT [FK_TablesCategories_tbl_branches]
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Tables]')
                                          AND name = 'TableCategoryId'
                                 )
                                 begin
								 alter table tbl_Tables
                                 add TableCategoryId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_TablesCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables]  WITH CHECK ADD  CONSTRAINT [FK_tbl_Tables_TablesCategories] FOREIGN KEY([TableCategoryId])
REFERENCES [dbo].[TablesCategories] ([Id])";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_Tables_TablesCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_Tables]'))
ALTER TABLE [dbo].[tbl_Tables] CHECK CONSTRAINT [FK_tbl_Tables_TablesCategories]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * From TablesCategories)
BEGIN
if Exists(select * from tbl_Tables)
begin
insert into TablesCategories(Id,No,IsAvailable,Name,BranchId)
select Top  1 cast (Id as nvarchar(50)) as Id,Id as No,1 as IsAvailable,N'الصالة الرئيسية' as Name,Id as BranchId  from tbl_branches

update tbl_Tables set TableCategoryId=(select top 1 Id from TablesCategories)
end
End";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'BackupPath'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add BackupPath nvarchar(MAX) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_users]')
                                          AND name = 'CommandsPassword'
                                 )
                                 begin
								 alter table tbl_users
                                 add CommandsPassword nvarchar(max) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'IsDeleted'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add IsDeleted bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[View_SoldItems]
AS
SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PriceList, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.Quantity * - 1 ELSE dbo.tbl_sale_bill_transactions.Quantity END AS Quantity, 
                         CASE WHEN is_refund = 1 THEN dbo.tbl_sale_bill_transactions.TotalPrice * - 1 ELSE dbo.tbl_sale_bill_transactions.TotalPrice END AS TotalPrice, dbo.tbl_SaleBills.Count, dbo.tbl_SaleBills.Client_Id, dbo.tbl_SaleBills.type, 
                         dbo.tbl_SaleBills.is_refund, dbo.tbl_SaleBills.Session_Id, dbo.tbl_SaleBills.User_Id, dbo.tbl_SaleBills.SalaCaptinId, dbo.tbl_SaleBills.DeliveryManId, dbo.tbl_SaleBills.BranchId, dbo.tbl_SaleBills.IsDeleted, 
                         dbo.tbl_SaleBills.TableId, dbo.tbl_SaleBills.DailyCount, dbo.tbl_SaleBills.YearCount, dbo.tbl_SaleBills.Is_Cash, dbo.tbl_SaleBills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS SoldUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit, dbo.tbl_sale_bill_transactions.TotalCost, 
                         dbo.tbl_sale_bill_transactions.UnitCost, dbo.tbl_categories.MenuId
FROM            dbo.tbl_product INNER JOIN
                         dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                         dbo.tbl_sale_bill_transactions ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id INNER JOIN
                         dbo.tbl_SaleBills ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id INNER JOIN
                         dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                         dbo.tbl_units AS tbl_units_1 ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
WHERE        (dbo.tbl_SaleBills.IsDeleted <> 1 OR dbo.tbl_SaleBills.IsDeleted IS NULL) AND (dbo.tbl_sale_bill_transactions.IsDeleted <> 1 OR dbo.tbl_sale_bill_transactions.IsDeleted IS NULL)";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_ComponentCategories]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_ComponentCategories](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[No] [int] NULL,
                            	[Name] [nvarchar](50) NOT NULL,
                            	[Description] [nvarchar](max) NULL,
                            	[ImagePath] [nvarchar](max) NULL,
                            	[IsDeleted] [bit] NULL,
                             CONSTRAINT [PK_tbl_ComponentCategories] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_component]')
                                          AND name = 'CategoryId'
                                 )
                                 begin
								 alter table tbl_component
                                 add CategoryId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_ComponentCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
                            ALTER TABLE [dbo].[tbl_component]  WITH CHECK ADD  CONSTRAINT [FK_tbl_component_tbl_ComponentCategories] FOREIGN KEY([CategoryId])
                            REFERENCES [dbo].[tbl_ComponentCategories] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_component_tbl_ComponentCategories]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_component]'))
                            ALTER TABLE [dbo].[tbl_component] CHECK CONSTRAINT [FK_tbl_component_tbl_ComponentCategories]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'SaleByStoreBalance'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add SaleByStoreBalance bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]')
                                          AND name = 'Cost'
                                 )
                                 begin
								 alter table tbl_manufactoring_used_components
                                 add Cost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_used_components]')
                                          AND name = 'TotalCost'
                                 )
                                 begin
								 alter table tbl_manufactoring_used_components
                                 add TotalCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]')
                                          AND name = 'Cost'
                                 )
                                 begin
								 alter table tbl_manufactoring_produced_components
                                 add Cost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_manufactoring_produced_components]')
                                          AND name = 'TotalCost'
                                 )
                                 begin
								 alter table tbl_manufactoring_produced_components
                                 add TotalCost decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'UseBillTypeInDailyCounts'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add UseBillTypeInDailyCounts bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]')
                                          AND name = 'Difference'
                                 )
                                 begin
								 alter table tbl_casher_sessions
                                 add Difference decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'Description'
                                 )
                                 begin
								 alter table tbl_product
                                 add Description nvarchar(500) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeConstraints]') AND type in (N'U'))
                                BEGIN
                                CREATE TABLE [dbo].[tbl_MoneySafeConstraints](
                                	[Id] [int] NOT NULL,
                                	[Name] [nvarchar](50) NULL,
                                	[InsertDate] [datetime] NULL,
                                	[LastModifiedDate] [datetime] NULL,
                                	[IsDeleted] [bit] NULL,
                                 CONSTRAINT [PK_tbl_MoneySafeConstraints] PRIMARY KEY CLUSTERED 
                                (
                                	[Id] ASC
                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]') AND type in (N'U'))
                                BEGIN
                                CREATE TABLE [dbo].[tbl_MoneySafes](
                                	[Id] [nvarchar](50) NOT NULL,
                                	[BranchId] [int] NOT NULL,
                                	[Name] [nvarchar](50) NULL,
                                	[OpenBalance] [decimal](18, 2) NULL,
                                	[InsertDate] [datetime] NULL,
                                	[LastModifiedDate] [datetime] NULL,
                                	[IsDeleted] [bit] NULL,
                                 CONSTRAINT [PK_tbl_money_safes] PRIMARY KEY CLUSTERED 
                                (
                                	[Id] ASC
                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafes_tbl_branches] FOREIGN KEY([BranchId])
                                REFERENCES [dbo].[tbl_branches] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes] CHECK CONSTRAINT [FK_tbl_MoneySafes_tbl_branches]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]') AND type in (N'U'))
                                BEGIN
                                CREATE TABLE [dbo].[tbl_MoneySafeTrxs](
                                	[Id] [nvarchar](50) NOT NULL,
                                	[No] [int] NOT NULL,
                                	[Notes] [nvarchar](250) NULL,
                                	[Date] [datetime] NOT NULL,
                                	[MoneyIn] [decimal](18, 2) NULL,
                                	[MoneyOut] [decimal](18, 2) NULL,
                                	[ConstraintId] [int] NOT NULL,
                                	[SafeId] [nvarchar](50) NULL,
                                	[CasherMachineId] [int] NULL,
                                	[SessionId] [nvarchar](50) NULL,
                                	[InsertDate] [datetime] NULL,
                                	[LastModifiedDate] [datetime] NULL,
                                	[IsDeleted] [bit] NULL,
                                	[BillId] [nvarchar](50) NULL,
                                 CONSTRAINT [PK_tbl_MoneySafeTrxs] PRIMARY KEY CLUSTERED 
                                (
                                	[Id] ASC
                                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY]
                                END
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafes_tbl_branches] FOREIGN KEY([BranchId])
                                REFERENCES [dbo].[tbl_branches] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafes_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]'))
                                ALTER TABLE [dbo].[tbl_MoneySafes] CHECK CONSTRAINT [FK_tbl_MoneySafes_tbl_branches]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_casher_sessions] FOREIGN KEY([SessionId])
                                REFERENCES [dbo].[tbl_casher_sessions] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_casher_sessions]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines] FOREIGN KEY([CasherMachineId])
                                REFERENCES [dbo].[tbl_cashier_machines] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_cashier_machines]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_cashier_machines]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints] FOREIGN KEY([ConstraintId])
                                REFERENCES [dbo].[tbl_MoneySafeConstraints] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafeConstraints]
                                
                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafes] FOREIGN KEY([SafeId])
                                REFERENCES [dbo].[tbl_MoneySafes] ([Id])
                                
                                IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                                ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_MoneySafes]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_box_inout]')
                                          AND name = 'SafeTrxID'
                                 )
                                 begin
								 alter table tbl_box_inout
                                 add SafeTrxID nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'SalaryTypeId'
                                 )
                                 begin
								 alter table tbl_salary
                                 add SalaryTypeId int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'StandardValue'
                                 )
                                 begin
								 alter table tbl_salary
                                 add StandardValue decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'ExtraValue'
                                 )
                                 begin
								 alter table tbl_salary
                                 add ExtraValue decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'DiscountValue'
                                 )
                                 begin
								 alter table tbl_salary
                                 add DiscountValue decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'NetSalary'
                                 )
                                 begin
								 alter table tbl_salary
                                 add NetSalary decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'Month'
                                 )
                                 begin
								 alter table tbl_salary
                                 add Month int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'Year'
                                 )
                                 begin
								 alter table tbl_salary
                                 add Year int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_salary]')
                                          AND name = 'DueDate'
                                 )
                                 begin
								 alter table tbl_salary
                                 add DueDate datetime null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_attendance]')
                                          AND name = 'IsLeaveInNextDay'
                                 )
                                 begin
								 alter table tbl_attendance
                                 add IsLeaveInNextDay bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_employees]')
                                          AND name = 'WorkHoursPerDay'
                                 )
                                 begin
								 alter table tbl_employees
                                 add WorkHoursPerDay int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SalaCaptain]')
                                          AND name = 'RelatedSalaId'
                                 )
                                 begin
								 alter table tbl_SalaCaptain    
                                 add RelatedSalaId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'SalesBySession'
                                 )
                                 begin
								 alter table tbl_branches    
                                 add SalesBySession bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[View_SoldItems]
AS
SELECT        
    dbo.tbl_SaleBills.SysK,
    dbo.tbl_product.Id, 
    dbo.tbl_product.No, 
    dbo.tbl_product.Barcode, 
    dbo.tbl_product.Name, 
    dbo.tbl_product.PriceList, 
    dbo.tbl_product.Category_Id, 
    dbo.tbl_categories.category_name, 

    CASE WHEN dbo.tbl_SaleBills.is_refund = 1 
         THEN dbo.tbl_sale_bill_transactions.Quantity * -1 
         ELSE dbo.tbl_sale_bill_transactions.Quantity 
    END AS Quantity, 

    CASE WHEN dbo.tbl_SaleBills.is_refund = 1 
         THEN dbo.tbl_sale_bill_transactions.TotalPrice * -1 
         ELSE dbo.tbl_sale_bill_transactions.TotalPrice 
    END AS TotalPrice, 

    dbo.tbl_SaleBills.Count, 
    dbo.tbl_SaleBills.Client_Id, 
    dbo.tbl_SaleBills.type, 
    dbo.tbl_SaleBills.is_refund, 
    dbo.tbl_SaleBills.Session_Id, 
    dbo.tbl_SaleBills.User_Id, 
    dbo.tbl_SaleBills.SalaCaptinId, 
    dbo.tbl_SaleBills.DeliveryManId, 
    dbo.tbl_SaleBills.BranchId, 
    dbo.tbl_SaleBills.IsDeleted, 
    dbo.tbl_SaleBills.TableId, 
    dbo.tbl_SaleBills.DailyCount, 
    dbo.tbl_SaleBills.YearCount, 
    dbo.tbl_SaleBills.Is_Cash, 
    dbo.tbl_SaleBills.Date, 

    dbo.tbl_product.UnitId, 
    dbo.tbl_units.Name AS ProductUnitName, 
    dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, 

    tbl_units_1.Name AS SoldUnitName, 
    tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit, 

    dbo.tbl_sale_bill_transactions.TotalCost, 
    dbo.tbl_sale_bill_transactions.UnitCost, 
    dbo.tbl_categories.MenuId, 
    dbo.tbl_SaleBills.IsDone, 
    dbo.tbl_sale_bill_transactions.DiscountValue, 
    dbo.tbl_casher_sessions.DateFrom AS StartSession

FROM dbo.tbl_product

LEFT JOIN dbo.tbl_categories 
    ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id
    AND dbo.tbl_categories.SysK = dbo.tbl_product.SysK

INNER JOIN dbo.tbl_sale_bill_transactions 
    ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id
    AND dbo.tbl_sale_bill_transactions.SysK = dbo.tbl_product.SysK

INNER JOIN dbo.tbl_SaleBills 
    ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id
    AND dbo.tbl_SaleBills.SysK = dbo.tbl_sale_bill_transactions.SysK

INNER JOIN dbo.tbl_units 
    ON dbo.tbl_product.UnitId = dbo.tbl_units.Id
    AND dbo.tbl_units.SysK = dbo.tbl_product.SysK

INNER JOIN dbo.tbl_units AS tbl_units_1 
    ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
    AND tbl_units_1.SysK = dbo.tbl_sale_bill_transactions.SysK

INNER JOIN dbo.tbl_casher_sessions 
    ON dbo.tbl_SaleBills.Session_Id = dbo.tbl_casher_sessions.Id
    AND dbo.tbl_casher_sessions.SysK = dbo.tbl_SaleBills.SysK

WHERE 
    (dbo.tbl_SaleBills.IsDeleted <> 1 OR dbo.tbl_SaleBills.IsDeleted IS NULL)
    AND (dbo.tbl_sale_bill_transactions.IsDeleted <> 1 OR dbo.tbl_sale_bill_transactions.IsDeleted IS NULL)
    AND (dbo.tbl_product.IsDeleted <> 1 OR dbo.tbl_product.IsDeleted IS NULL)
    AND (dbo.tbl_categories.IsDeleted <> 1 OR dbo.tbl_categories.IsDeleted IS NULL)
    AND (dbo.tbl_units.IsDeleted <> 1 OR dbo.tbl_units.IsDeleted IS NULL)
    AND (tbl_units_1.IsDeleted <> 1 OR tbl_units_1.IsDeleted IS NULL)
    AND (dbo.tbl_casher_sessions.IsDeleted <> 1 OR dbo.tbl_casher_sessions.IsDeleted IS NULL)";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'VisaPaid'
                                 )
                                 begin
								 alter table tbl_SaleBills    
                                 add VisaPaid decimal(18,3) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
                                          AND name = 'TransactionId'
                                 )
                                 begin
								 alter table tbl_stock_permissions_info    
                                 add TransactionId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Additions]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Additions](
	[Id] [nvarchar](50) NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[No] [int] NULL,
	[Name] [nvarchar](100) NULL,
	[Price] [decimal](18, 2) NULL,
	[ParentId] [nvarchar](50) NULL,
	[IsDeleted] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_Additions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductAdditions]') AND type in (N'U'))
                           BEGIN
                           CREATE TABLE [dbo].[ProductAdditions](
                           	[Id] [nvarchar](50) NOT NULL,
                           	[ProductId] [nvarchar](50) NULL,
                           	[AdditionId] [nvarchar](50) NULL,
                           	[IsDeleted] [bit] NULL,
                            CONSTRAINT [PK_ProductAdditions] PRIMARY KEY CLUSTERED 
                           (
                           	[Id] ASC
                           )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                           ) ON [PRIMARY]
                           END
                           
                                                     
                           IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions]  WITH CHECK ADD  CONSTRAINT [FK_ProductAdditions_tbl_product] FOREIGN KEY([ProductId])
                           REFERENCES [dbo].[tbl_product] ([Id])
                           
                           IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_tbl_product]
                           ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                   SELECT*
                                   FROM   sys.columns
                                   WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                            AND name = 'IsAddition'
                                   )
                                   begin
			  					 alter table tbl_product    
                                   add IsAddition bit null default(0);
                                   end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                   SELECT*
                                   FROM   sys.columns
                                   WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                            AND name = 'AdditionParentId'
                                   )
                                   begin
			  					 alter table tbl_product    
                                   add AdditionParentId nvarchar(50) null;
                                   end";
            ExcuteNonQuery(Con, commandText);



            commandText = @"IF NOT EXISTS (
                                   SELECT*
                                   FROM   sys.columns
                                   WHERE  object_id = OBJECT_ID(N'[dbo].[ProductAdditions]')
                                            AND name = 'ProductAdditionId'
                                   )
                                   begin
			  					 alter table ProductAdditions    
                                   add ProductAdditionId nvarchar(50) null;
                                   end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_productAddition]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                            ALTER TABLE [dbo].[ProductAdditions]  WITH CHECK ADD  CONSTRAINT [FK_ProductAdditions_tbl_productAddition] FOREIGN KEY([ProductAdditionId])
                            REFERENCES [dbo].[tbl_product] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_tbl_productAddition]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                            ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_tbl_productAddition]

 
                           IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_Additions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions] CHECK CONSTRAINT [FK_ProductAdditions_Additions]

                           IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ProductAdditions_Additions1]') AND parent_object_id = OBJECT_ID(N'[dbo].[ProductAdditions]'))
                           ALTER TABLE [dbo].[ProductAdditions]  WITH CHECK ADD  CONSTRAINT [FK_ProductAdditions_Additions1] FOREIGN KEY([AdditionId])
                           REFERENCES [dbo].[tbl_product] ([Id])
                            ";
            ExcuteNonQuery(Con, commandText);

         

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_employees_consumption_details]')
                                          AND name = 'Price'
                                 )
                                 begin
								 alter table tbl_employees_consumption_details
                                 add Price decimal(18,2) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'PersonsCount'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add PersonsCount int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'TableTime'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add TableTime nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Rooms]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[Rooms](
	[Id] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](100) NULL,
	[IsDeleted] [bit] NULL,
	[BranchId] [int] NOT NULL,
 CONSTRAINT [PK_Rooms] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

                                                                                                    
                           ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RoomDevices]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[RoomDevices](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[Name] [nvarchar](50) NULL,
                            	[RoomId] [nvarchar](50) NOT NULL,
                            	[IsDeleted] [bit] NULL,
                            	[BranchId] [int] NOT NULL,
                             CONSTRAINT [PK_RoomDevices] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RoomDevices_Rooms]') AND parent_object_id = OBJECT_ID(N'[dbo].[RoomDevices]'))
                            ALTER TABLE [dbo].[RoomDevices]  WITH CHECK ADD  CONSTRAINT [FK_RoomDevices_Rooms] FOREIGN KEY([RoomId])
                            REFERENCES [dbo].[Rooms] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_RoomDevices_Rooms]') AND parent_object_id = OBJECT_ID(N'[dbo].[RoomDevices]'))
                            ALTER TABLE [dbo].[RoomDevices] CHECK CONSTRAINT [FK_RoomDevices_Rooms]

                                                                                                    
                           ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'RoomId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add RoomId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[Rooms]')
                                          AND name = 'No'
                                 )
                                 begin
								 alter table Rooms
                                 add No int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[RoomDevices]')
                                          AND name = 'No'
                                 )
                                 begin
								 alter table RoomDevices
                                 add No int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'DeviceId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add DeviceId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_RoomDevices]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills]  WITH CHECK ADD  CONSTRAINT [FK_tbl_SaleBills_RoomDevices] FOREIGN KEY([DeviceId])
REFERENCES [dbo].[RoomDevices] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_RoomDevices]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
ALTER TABLE [dbo].[tbl_SaleBills] CHECK CONSTRAINT [FK_tbl_SaleBills_RoomDevices]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Company]')
                                          AND name = 'EMenuUserId'
                                 )
                                 begin
								 alter table tbl_Company
                                 add EMenuUserId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Company]')
                                          AND name = 'EMenuId'
                                 )
                                 begin
								 alter table tbl_Company
                                 add EMenuId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[ItemsMenus]')
                                          AND name = 'EMenuMainCategoryId'
                                 )
                                 begin
								 alter table ItemsMenus
                                 add EMenuMainCategoryId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'EMenuSubCategoryId'
                                 )
                                 begin
								 alter table tbl_categories
                                 add EMenuSubCategoryId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'EMenuProductId'
                                 )
                                 begin
								 alter table tbl_product
                                 add EMenuProductId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_products_parents]')
                                          AND name = 'EMenuProductId'
                                 )
                                 begin
								 alter table tbl_products_parents
                                 add EMenuProductId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'EMenuBillId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add EMenuBillId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'EMenuTransactionId'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add EMenuTransactionId int null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

           

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[View_PurchaseItems]'))
                            EXEC dbo.sp_executesql @statement = N'CREATE VIEW [dbo].[View_PurchaseItems]
                            AS
                            SELECT        dbo.tbl_product.Id, dbo.tbl_product.No, dbo.tbl_product.Barcode, dbo.tbl_product.Name, dbo.tbl_product.PurchasePrice, dbo.tbl_product.Category_Id, dbo.tbl_categories.category_name, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity END AS Quantity, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice END AS TotalPrice, dbo.tbl_purchase_bills.ExternalBillNo, dbo.tbl_purchase_bills.Client_Id,
                         dbo.tbl_purchase_bills.Is_Refund, dbo.tbl_purchase_bills.Session_Id, dbo.tbl_purchase_bills.casher_Id,  dbo.tbl_purchase_bills.Branch_Id, dbo.tbl_purchase_bills.IsDeleted AS DeletedPurchaseBills, 
                         dbo.tbl_purchase_bills.Date, dbo.tbl_product.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS PurchaseUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit,
                         dbo.tbl_Purchase_Bill_Transactions.UnitPrice, dbo.tbl_categories.MenuId, dbo.tbl_purchase_bills.IsDeleted,  dbo.tbl_Purchase_Bill_Transactions.DiscountValue, dbo.tbl_casher_sessions.DateFrom AS StartSession
                         FROM            dbo.tbl_product INNER JOIN
                                                  dbo.tbl_categories ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id INNER JOIN
                                                  dbo.tbl_Purchase_Bill_Transactions ON dbo.tbl_product.Id = dbo.tbl_Purchase_Bill_Transactions.ItemId INNER JOIN
                                                  dbo.tbl_purchase_bills ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id = dbo.tbl_purchase_bills.Id INNER JOIN
                                                  dbo.tbl_units ON dbo.tbl_product.UnitId = dbo.tbl_units.Id INNER JOIN
                                                  dbo.tbl_units AS tbl_units_1 ON dbo.tbl_Purchase_Bill_Transactions.UnitId = tbl_units_1.Id INNER JOIN
                                                  dbo.tbl_casher_sessions ON dbo.tbl_purchase_bills.Session_Id = dbo.tbl_casher_sessions.Id
                         WHERE        (dbo.tbl_purchase_bills.IsDeleted <> 1 OR
                         dbo.tbl_purchase_bills.IsDeleted IS NULL) '";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[View_PurchasedComponets]'))
                            EXEC dbo.sp_executesql @statement = N'CREATE VIEW [dbo].[View_PurchasedComponets]
                            AS
                              SELECT        dbo.tbl_component.Id, dbo.tbl_component.No, dbo.tbl_component.Barcode, dbo.tbl_component.Name, dbo.tbl_component.PurchasePrice, dbo.tbl_component.CategoryId, dbo.tbl_ComponentCategories.Name AS CategoryName, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity END AS Quantity, 
                         CASE WHEN Is_Refund = 1 THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * - 1 ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice END AS TotalPrice, dbo.tbl_purchase_bills.ExternalBillNo, dbo.tbl_purchase_bills.Client_Id,
                         dbo.tbl_purchase_bills.Is_Refund, dbo.tbl_purchase_bills.Session_Id, dbo.tbl_purchase_bills.casher_Id,  dbo.tbl_purchase_bills.Branch_Id, dbo.tbl_purchase_bills.IsDeleted AS IsDeletedComponentsBills, 
                         dbo.tbl_purchase_bills.Date, dbo.tbl_component.UnitId, dbo.tbl_units.Name AS ProductUnitName, 
                         dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, tbl_units_1.Name AS PurchaseUnitName, tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit, 
                         dbo.tbl_Purchase_Bill_Transactions.UnitPrice,  dbo.tbl_Purchase_Bill_Transactions.DiscountValue, dbo.tbl_casher_sessions.DateFrom AS StartSession
                         FROM            dbo.tbl_component INNER JOIN
                                                  dbo.tbl_ComponentCategories ON dbo.tbl_component.CategoryId = dbo.tbl_ComponentCategories.Id INNER JOIN
                                                  dbo.tbl_Purchase_Bill_Transactions ON dbo.tbl_component.Id = dbo.tbl_Purchase_Bill_Transactions.Component_Id INNER JOIN
                                                  dbo.tbl_purchase_bills ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id = dbo.tbl_purchase_bills.Id INNER JOIN
                                                  dbo.tbl_units ON dbo.tbl_component.UnitId = dbo.tbl_units.Id INNER JOIN
                                                  dbo.tbl_units AS tbl_units_1 ON dbo.tbl_Purchase_Bill_Transactions.UnitId = tbl_units_1.Id INNER JOIN
                                                  dbo.tbl_casher_sessions ON dbo.tbl_purchase_bills.Session_Id = dbo.tbl_casher_sessions.Id
                         WHERE        (dbo.tbl_purchase_bills.IsDeleted <> 1 OR
                         dbo.tbl_purchase_bills.IsDeleted IS NULL)  '";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TempSaleBills]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[TempSaleBills](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[Date] [datetime] NOT NULL,
                            	[Count] [int] NOT NULL,
                            	[Client_Id] [nvarchar](50) NULL,
                            	[Client_Name] [nvarchar](50) NULL,
                            	[Client_Address] [nvarchar](max) NULL,
                            	[Client_Phone] [nvarchar](50) NULL,
                            	[User_Id] [nvarchar](50) NULL,
                            	[type] [nvarchar](50) NULL,
                            	[IsDeleted] [bit] NULL,
                            	[BranchId] [int] NULL,
                            	[Total] [decimal](18, 2) NULL,
                            	[DiscountPercent] [decimal](18, 2) NULL,
                            	[DiscountValue] [decimal](18, 2) NULL,
                            	[TotalAfterDiscount] [decimal](18, 2) NULL,
                            	[Service] [decimal](18, 2) NULL,
                            	[TotalAfterService] [decimal](18, 2) NULL,
                            	[VatPercent] [decimal](18, 2) NULL,
                            	[VatValue] [decimal](18, 2) NULL,
                            	[TotalAfterVat] [decimal](18, 2) NULL,
                            	[ChargingCost] [decimal](18, 2) NULL,
                            	[FinalValue] [decimal](18, 2) NULL,
                            	[IsAccepted] [bit] NULL,
                            	[BillId] [nvarchar](50) NULL,
                             CONSTRAINT [PK_TempSaleBills] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_admin]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_admin](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[UserId] [nvarchar](max) NOT NULL,
                            	[InsertDate] [datetime] NULL,
                            	[LastModifiedDate] [datetime] NULL,
                            	[IsDeleted] [bit] NULL,
                             CONSTRAINT [PK_tbl_admin] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END
                            ";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TempTransactions]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[TempTransactions](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[tempsale_bill_Id] [nvarchar](50) NOT NULL,
                            	[Product_Id] [nvarchar](50) NULL,
                            	[Name] [nvarchar](90) NULL,
                            	[No] [int] NULL,
                            	[ComponentId] [nvarchar](50) NULL,
                            	[UnitPrice] [decimal](18, 2) NULL,
                            	[TotalBeforeDiscont] [decimal](18, 2) NULL,
                            	[DiscountPercent] [decimal](18, 2) NULL,
                            	[DiscountValue] [decimal](18, 2) NULL,
                            	[TotalPrice] [decimal](18, 2) NULL,
                            	[Quantity] [decimal](18, 3) NULL,
                            	[UnitId] [nvarchar](50) NULL,
                            	[Notes] [nvarchar](max) NULL,
                            	[RelatedTransactionId] [nvarchar](50) NULL,
                            	[UnitCost] [decimal](18, 2) NULL,
                            	[TotalCost] [decimal](18, 2) NULL,
                            	[IsDeleted] [bit] NULL,
                             CONSTRAINT [PK_TempTransactions] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills]  WITH CHECK ADD  CONSTRAINT [FK_TempSaleBills_tbl_clients] FOREIGN KEY([Client_Id])
                            REFERENCES [dbo].[tbl_clients] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills] CHECK CONSTRAINT [FK_TempSaleBills_tbl_clients]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills]  WITH CHECK ADD  CONSTRAINT [FK_TempSaleBills_tbl_users] FOREIGN KEY([User_Id])
                            REFERENCES [dbo].[tbl_users] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempSaleBills_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempSaleBills]'))
                            ALTER TABLE [dbo].[TempSaleBills] CHECK CONSTRAINT [FK_TempSaleBills_tbl_users]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_component] FOREIGN KEY([ComponentId])
                            REFERENCES [dbo].[tbl_component] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_component]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_product] FOREIGN KEY([Product_Id])
                            REFERENCES [dbo].[tbl_product] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_product]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_tbl_units] FOREIGN KEY([UnitId])
                            REFERENCES [dbo].[tbl_units] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_tbl_units]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_TempSaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions]  WITH CHECK ADD  CONSTRAINT [FK_TempTransactions_TempSaleBills] FOREIGN KEY([tempsale_bill_Id])
                            REFERENCES [dbo].[TempSaleBills] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_TempTransactions_TempSaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[TempTransactions]'))
                            ALTER TABLE [dbo].[TempTransactions] CHECK CONSTRAINT [FK_TempTransactions_TempSaleBills]";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'paymentTypeId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add paymentTypeId int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'RestPaid'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add RestPaid decimal(18,3) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"alter table tbl_users alter column user_password nvarchar(max) null";
            ExcuteNonQuery(Con, commandText);

            commandText = @"update tbl_SaleBills set CashPaid = FinalValue Where CashPaid = 0 and Client_Name = N'' and is_refund = 1
                            update tbl_SaleBills set paymentTypeId = 1 Where FinalValue = CashPaid and paymentTypeId is null
                            update tbl_SaleBills set paymentTypeId = 1 Where FinalValue <> CashPaid and paymentTypeId is null
                            update tbl_SaleBills set VisaPaid = 0 where VisaPaid is NULL
                            update tbl_SaleBills set RestPaid = 0 where FinalValue = (CashPaid + VisaPaid) and RestPaid is null
                            update tbl_SaleBills set RestPaid = FinalValue - (CashPaid + VisaPaid) where FinalValue <> (CashPaid + VisaPaid) and RestPaid is null";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'IsTimeStop'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add IsTimeStop bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'AddedDate'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add AddedDate datetime null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'PartsCount'
                                 )
                                 begin
								 alter table tbl_product
                                 add PartsCount int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'SpicyNormalPopUp'
                                 )
                                 begin
								 alter table tbl_product
                                 add SpicyNormalPopUp bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sizes]')
                                          AND name = 'OrderNo'
                                 )
                                 begin
								 alter table tbl_sizes
                                 add OrderNo int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  NOT EXISTS (SELECT * FROM sys.objects 
                            WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryAreaCosts]') AND type in (N'U'))
                            Begin
							CREATE TABLE [dbo].[DeliveryAreaCosts](
								[Id] [nvarchar](50) NOT NULL,
								[No] [int] NULL,
								[AreaName] [nvarchar](max) NOT NULL,
								[DeliveryCost] [decimal](18, 2) NULL,
                                [InsertDate] [datetime] NULL,
                                [LastModifiedDate] [datetime] NULL,
                                [IsDeleted] [bit] NULL,
							 CONSTRAINT [PK_DeliveryAreaCosts] PRIMARY KEY CLUSTERED 
							(
								[Id] ASC
							)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
							) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
							end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'DeliveryAreaCostId'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add DeliveryAreaCostId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientAddresses]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[ClientAddresses](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[ClientId] [nvarchar](50) NOT NULL,
                            	[Address] [nvarchar](max) NULL,
                            	[IsDeleted] [bit] NULL,
                            	[InsertDate] [datetime] NULL,
                            	[LastModifiedDate] [datetime] NULL,
                             CONSTRAINT [PK_ClientAddresses] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientPhones]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[ClientPhones](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[ClientId] [nvarchar](50) NOT NULL,
                            	[PhoneNo] [nvarchar](50) NULL,
                            	[IsDeleted] [bit] NULL,
                            	[InsertDate] [datetime] NULL,
                            	[LastModifiedDate] [datetime] NULL,
                             CONSTRAINT [PK_ClientPhones] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientAddresses_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientAddresses]'))
                            ALTER TABLE [dbo].[ClientAddresses]  WITH CHECK ADD  CONSTRAINT [FK_ClientAddresses_tbl_clients] FOREIGN KEY([ClientId])
                            REFERENCES [dbo].[tbl_clients] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientAddresses_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientAddresses]'))
                            ALTER TABLE [dbo].[ClientAddresses] CHECK CONSTRAINT [FK_ClientAddresses_tbl_clients]
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientPhones_ClientPhones]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientPhones]'))
                            ALTER TABLE [dbo].[ClientPhones]  WITH CHECK ADD  CONSTRAINT [FK_ClientPhones_ClientPhones] FOREIGN KEY([ClientId])
                            REFERENCES [dbo].[tbl_clients] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientPhones_ClientPhones]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientPhones]'))
                            ALTER TABLE [dbo].[ClientPhones] CHECK CONSTRAINT [FK_ClientPhones_ClientPhones]
                            ";
            ExcuteNonQuery(Con, commandText);
            
            commandText = @"INSERT INTO ClientPhones (Id, ClientId ,PhoneNo, IsDeleted, InsertDate, SysK)
                            SELECT SUBSTRING(Id, 1, 10),Id, client_phone ,Is_Deleted,AddDate,SysK  FROM tbl_clients
                            where Id not in (select ClientId from ClientPhones)";
            ExcuteNonQuery(Con, commandText);

            commandText = @" INSERT INTO ClientAddresses(Id, ClientId, Address, IsDeleted, InsertDate, SysK)
                            SELECT  'B1-' + SUBSTRING(Id, 1, 12),Id, client_address ,Is_Deleted, AddDate, SysK FROM tbl_clients
                            where Id not in (select ClientId from ClientAddresses)";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF  EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_box_inout]')
                                          AND name = 'Side'
                                 )
                                 begin
								 alter table tbl_box_inout
                                 alter column Side  nvarchar(MAX) not null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'WhatsappActive'
                                 )
                                 begin
								 alter table tbl_branches
                                 add WhatsappActive bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'WhatsappNo'
                                 )
                                 begin
								 alter table tbl_branches
                                 add WhatsappNo nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'IsSaleCash'
                                 )
                                 begin
								 alter table tbl_branches
                                 add IsSaleCash bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'Name'
                                 )
                                 begin
								 alter table tbl_product
                                 alter column Name  nvarchar(MAX) not null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'WeightBarcodeUsingTotal'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add WeightBarcodeUsingTotal bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'WeighBalanceStartCode'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add WeighBalanceStartCode nvarchar(50)  null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_categories]')
                                          AND name = 'DiscountPer'
                                 )
                                 begin
								 alter table tbl_categories
                                 add DiscountPer decimal(18, 2) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'IsNotVisible'
                                 )
                                 begin
								 alter table tbl_product
                                 add IsNotVisible bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'IsKidsArea'
                                 )
                                 begin
								 alter table tbl_branches
                                 add IsKidsArea bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_productsPriceSegment](
                            	[Id] [nvarchar](50) NOT NULL,
                            	[ProductId] [nvarchar](50) NOT NULL,
                            	[UnitId] [nvarchar](50) NOT NULL,
                            	[MinQ] [decimal](18, 2) NOT NULL,
                            	[MaxQ] [decimal](18, 2) NOT NULL,
                            	[Price] [decimal](18, 2) NOT NULL,
                            	[IsDeleted] [bit] NOT NULL,
                             CONSTRAINT [PK_tbl_productsPriceSegment] PRIMARY KEY CLUSTERED 
                            (
                            	[Id] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productsPriceSegment_tbl_product] FOREIGN KEY([ProductId])
                            REFERENCES [dbo].[tbl_product] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment] CHECK CONSTRAINT [FK_tbl_productsPriceSegment_tbl_product]
                            

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment]  WITH CHECK ADD  CONSTRAINT [FK_tbl_productsPriceSegment_tbl_units] FOREIGN KEY([UnitId])
                            REFERENCES [dbo].[tbl_units] ([Id])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_productsPriceSegment_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_productsPriceSegment]'))
                            ALTER TABLE [dbo].[tbl_productsPriceSegment] CHECK CONSTRAINT [FK_tbl_productsPriceSegment_tbl_units]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_product]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_product
                                 add Notes nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add Notes nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            //            commandText = @"IF NOT EXISTS (
            //                                 SELECT*
            //                                 FROM   sys.columns
            //                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //                                          AND name = 'UnitId'
            //                                 )
            //                                 begin
            //								 alter table tbl_stock_permissions_info
            //                                 add UnitId nvarchar(50) null;
            //                                 end

            //                                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component] FOREIGN KEY([component_Id])
            //REFERENCES [dbo].[tbl_component] ([Id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component]

            //IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product] FOREIGN KEY([ItemId])
            //REFERENCES [dbo].[tbl_product] ([Id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product]

            //IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_stock_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions] FOREIGN KEY([stock_permission_id])
            //REFERENCES [dbo].[tbl_stock_permissions] ([id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_stock_permissions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions]

            //IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units] FOREIGN KEY([TrxUnitId])
            //REFERENCES [dbo].[tbl_units] ([Id])

            //IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_stock_permissions_info_tbl_units]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]'))
            //ALTER TABLE [dbo].[tbl_stock_permissions_info] CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units]
            //";

            //            ExcuteNonQuery(Con, commandText);

            commandText = @"--------------------------------------------
-- 1️⃣ إضافة العمود TrxUnitId (بدون تكرار)
--------------------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
      AND name = 'TrxUnitId'
)
BEGIN
    -- لو فيه UnitId، نغير اسمه
    IF EXISTS (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
          AND name = 'UnitId'
    )
    BEGIN
        EXEC sp_rename 'dbo.tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN';
    END
    ELSE
    BEGIN
        ALTER TABLE [dbo].[tbl_stock_permissions_info]
        ADD [TrxUnitId] NVARCHAR(50) NULL;
    END
END


--------------------------------------------
-- 2️⃣ FK: tbl_stock_permissions_info → tbl_component
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_component'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component] 
        FOREIGN KEY([component_Id])
        REFERENCES [dbo].[tbl_component] ([Id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_component];


--------------------------------------------
-- 3️⃣ FK: tbl_stock_permissions_info → tbl_product
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_product'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product] 
        FOREIGN KEY([ItemId])
        REFERENCES [dbo].[tbl_product] ([Id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_product];


--------------------------------------------
-- 4️⃣ FK: tbl_stock_permissions_info → tbl_stock_permissions
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_stock_permissions'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions] 
        FOREIGN KEY([stock_permission_id])
        REFERENCES [dbo].[tbl_stock_permissions] ([id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_stock_permissions];


--------------------------------------------
-- 5️⃣ FK: tbl_stock_permissions_info → tbl_units (TrxUnitId)
--------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_tbl_stock_permissions_info_tbl_units'
      AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
)
BEGIN
    ALTER TABLE [dbo].[tbl_stock_permissions_info]  WITH CHECK ADD  
        CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units] 
        FOREIGN KEY([TrxUnitId])
        REFERENCES [dbo].[tbl_units] ([Id]);
END

ALTER TABLE [dbo].[tbl_stock_permissions_info] 
    CHECK CONSTRAINT [FK_tbl_stock_permissions_info_tbl_units];
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'InKitchen'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add InKitchen bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]') AND type in (N'U'))
                                    BEGIN
                                    CREATE TABLE [dbo].[ClientsDiscounts](
                                    	[Id] [nvarchar](50) NOT NULL,
                                    	[No] [int] NULL,
                                    	[ClientId] [nvarchar](50) NOT NULL,
                                    	[Date] [datetime] NOT NULL,
                                    	[Notes] [nvarchar](max) NULL,
                                    	[Value] [decimal](18, 2) NOT NULL,
                                    	[SessionId] [nvarchar](50) NOT NULL,
                                    	[BranchId] [int] NOT NULL,
                                    	[UserId] [nvarchar](50) NOT NULL,
                                    	[InsertDate] [datetime] NULL,
                                    	[LastModifiedDate] [datetime] NULL,
                                    	[IsDeleted] [bit] NULL,
                                     CONSTRAINT [PK_ClientsDiscounts] PRIMARY KEY CLUSTERED 
                                    (
                                    	[Id] ASC
                                    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                                    END
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_branches] FOREIGN KEY([BranchId])
                                    REFERENCES [dbo].[tbl_branches] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_branches]
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_casher_sessions] FOREIGN KEY([SessionId])
                                    REFERENCES [dbo].[tbl_casher_sessions] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_casher_sessions]
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_clients] FOREIGN KEY([ClientId])
                                    REFERENCES [dbo].[tbl_clients] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_clients]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_clients]
                                    
                                    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_users] FOREIGN KEY([UserId])
                                    REFERENCES [dbo].[tbl_users] ([Id])
                                    
                                    IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
                                    ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_users]
                                    
                                    ";
                                    ExcuteNonQuery(Con, commandText);

             commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]')
                                          AND name = 'ClientPaymentId'
                                 )
                                 begin
								 alter table ClientsDiscounts
                                 add ClientPaymentId nvarchar(50) null ;
                                 end

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_ClientsDiscounts_tbl_client_payments] FOREIGN KEY([ClientPaymentId])
REFERENCES [dbo].[tbl_client_payments] ([Id])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ClientsDiscounts_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[ClientsDiscounts]'))
ALTER TABLE [dbo].[ClientsDiscounts] CHECK CONSTRAINT [FK_ClientsDiscounts_tbl_client_payments]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'UseSmallTableView'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add UseSmallTableView bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"update tbl_sale_bill_transactions set IsDeleted = 1 where sale_bill_Id in (select Id from tbl_SaleBills where IsDeleted = 1)
update tbl_stock_permissions set IsDeleted = 1  where ConstraintRowId in (select Id from tbl_SaleBills where IsDeleted = 1)
update tbl_stock_permissions_info set IsDeleted = 1 where stock_permission_id in (select Id from tbl_stock_permissions where IsDeleted = 1)";
            ExcuteNonQuery(Con, commandText);

           

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProductTypes]') AND type in (N'U'))
                             BEGIN
                             CREATE TABLE [dbo].[ProductTypes](
                             	[Id] [int] NOT NULL,
                             	[Name] [nvarchar](50) NOT NULL,
                              CONSTRAINT [PK_ProductTypes] PRIMARY KEY CLUSTERED 
                             (
                             	[Id] ASC
                             )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                             ) ON [PRIMARY]
                             END
                             
                            
                             
                             ";
            ExcuteNonQuery(Con, commandText);
            
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                              SELECT * 
                              FROM INFORMATION_SCHEMA.COLUMNS 
                              WHERE TABLE_NAME = 'tbl_product' 
                                AND COLUMN_NAME = 'TypeId' 
                          )
                          BEGIN
                              ALTER TABLE tbl_product
                              ADD TypeId int null -- أو النوع اللي يناسبك
                          END
                          ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                             SELECT * 
                             FROM INFORMATION_SCHEMA.COLUMNS 
                             WHERE TABLE_NAME = 'tbl_product' 
                               AND COLUMN_NAME = 'IfOfferSupportedCats'
                         )
                         BEGIN
                             ALTER TABLE tbl_product
                             ADD IfOfferSupportedCats nvarchar(max) null -- أو النوع اللي يناسبك
                         END
                         
                          ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                              SELECT * 
                              FROM INFORMATION_SCHEMA.COLUMNS 
                              WHERE TABLE_NAME = 'tbl_Company' 
                                AND COLUMN_NAME = 'DefaultCategoryId'
                          )
                          BEGIN
                              ALTER TABLE tbl_Company
                              ADD DefaultCategoryId nvarchar(50) null -- أو النوع اللي يناسبك
                          END ";
            ExcuteNonQuery(Con, commandText);


            

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UsingEMenu'
                                 )
                                 begin
								 alter table tbl_branches
                                 add UsingEMenu bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargeItemId'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargeItemId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargePrice1'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargePrice1 decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargePrice2'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargePrice2 decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MinimumChargePrice3'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MinimumChargePrice3 decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            //            commandText = @"IF EXISTS (
            //                                    SELECT*
            //                                    FROM   sys.columns
            //                                    WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //                                             AND name = 'UnitId'
            //                                    )
            //                                    begin
            //            EXEC sp_rename 'tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN';
            //                                    end";
            //            ExcuteNonQuery(Con, commandText);


            //            commandText = @"
            //IF EXISTS (
            //    SELECT 1
            //    FROM sys.columns
            //    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //      AND name = 'UnitId'
            //)
            //    AND NOT EXISTS (
            //        SELECT 1
            //        FROM sys.columns
            //        WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
            //          AND name = 'TrxUnitId'
            //    )
            //    EXEC sp_rename 'dbo.tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN'
            //";
            //            ExcuteNonQuery(Con, commandText);

//            commandText = @"IF EXISTS (
//    SELECT 1
//    FROM sys.columns
//    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
//      AND name = 'UnitId'
//)
//AND NOT EXISTS (
//    SELECT 1
//    FROM sys.columns
//    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_stock_permissions_info]')
//      AND name = 'TrxUnitId'
//)
//BEGIN
//    EXEC sp_rename 'dbo.tbl_stock_permissions_info.UnitId', 'TrxUnitId', 'COLUMN';
//END";
//            ExcuteNonQuery(Con, commandText);

            commandText = @"alter table tbl_manufactoring_used_components alter column Cost decimal(18,4) null
                            alter table tbl_manufactoring_used_components alter column TotalCost decimal(18,4) null
                            
                            alter table tbl_manufactoring_produced_components alter column Cost decimal(18,4) null
                            alter table tbl_manufactoring_produced_components alter column TotalCost decimal(18,4) null
                            
                            alter table tbl_Purchase_Bill_Transactions alter column Quantity decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column UnitPrice decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column TotalBeforeDiscont decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column DiscountPercent decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column DiscountValue decimal(18,4) null
                            alter table tbl_Purchase_Bill_Transactions alter column TotalPrice decimal(18,4) null";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'SaleStoreId'
                                 )
                                 begin
								 alter table tbl_branches
                                 add SaleStoreId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'PurchaseStoreId'
                                 )
                                 begin
								 alter table tbl_branches
                                 add PurchaseStoreId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'EMenuUsername'
                                 )
                                 begin
								 alter table tbl_branches
                                 add EMenuUsername nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'EMenuPassword'
                                 )
                                 begin
								 alter table tbl_branches
                                 add EMenuPassword nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CarType'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CarType nvarchar(100) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CarColor'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CarColor nvarchar(100) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'CarPlateNo'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add CarPlateNo nvarchar(100) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'AlwaysShowCategoriesinSaleScreen'
                                 )
                                 begin
								 alter table tbl_branches
                                 add AlwaysShowCategoriesinSaleScreen bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UseSameProductMultiTimsInSaleBill'
                                 )
                                 begin
								 alter table tbl_branches
                                 add UseSameProductMultiTimsInSaleBill bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_clients]')
                                          AND name = 'SeeYou'
                                 )
                                 begin
								 alter table tbl_clients
                                 add SeeYou bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);


             commandText = @"
DECLARE @tblname NVARCHAR(255);
DECLARE @sql NVARCHAR(MAX);

DECLARE table_cursor CURSOR FOR
SELECT [name] FROM sys.tables WHERE [type] = 'U' ORDER BY [name];

OPEN table_cursor;
FETCH NEXT FROM table_cursor INTO @tblname;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- CreatedDate
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'CreatedDate'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD CreatedDate DATETIME NULL;';
        EXEC sp_executesql @sql;
    END;

    -- LastModifiedDate
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'LastModifiedDate'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD LastModifiedDate DATETIME NULL;';
        EXEC sp_executesql @sql;
    END;

    -- LastActionUserId
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'LastActionUserId'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD LastActionUserId NVARCHAR(50) NULL;';
        EXEC sp_executesql @sql;
    END;

    -- CreatedUserId
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'CreatedUserId'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD CreatedUserId NVARCHAR(50) NULL;';
        EXEC sp_executesql @sql;
    END;

    -- SysK
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'SysK'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD SysK NVARCHAR(50) NULL;';
        EXEC sp_executesql @sql;
    END;

    -- SyssLd
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'SyssLd'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD SyssLd DATETIME NULL;';
        EXEC sp_executesql @sql;
    END;

    -- IsDeleted
    IF NOT EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tblname AND COLUMN_NAME = 'IsDeleted'
    )
    BEGIN
        SET @sql = N'ALTER TABLE [' + @tblname + N'] ADD IsDeleted BIT NULL;';
        EXEC sp_executesql @sql;
    END;

    FETCH NEXT FROM table_cursor INTO @tblname;
END;

CLOSE table_cursor;
DEALLOCATE table_cursor;
";

            ExcuteNonQuery(Con, commandText);



             commandText = @"
IF OBJECT_ID('dbo.ViewSoldItemsCache', 'U') IS NOT NULL
    DROP TABLE dbo.ViewSoldItemsCache;

SELECT * INTO dbo.ViewSoldItemsCache
FROM dbo.View_SoldItems;

CREATE INDEX IX_SoldItemsCache_Date ON dbo.ViewSoldItemsCache([Date]);
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'BarcodeSize'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add BarcodeSize int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'Name'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 alter column Name nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"-- Index لتحسين البحث عن الطاولات حسب الفئة و Id
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_Tables_CategoryId_Id'
      AND object_id = OBJECT_ID(N'dbo.tbl_Tables')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_Tables_CategoryId_Id
    ON dbo.tbl_Tables (TableCategoryId, Id);
END

-- Index لتحسين البحث عن الفواتير حسب TableId و حالة الفاتورة
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_TableId_Status'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_TableId_Status
    ON dbo.tbl_SaleBills (TableId, IsDeleted, IsDone)
    INCLUDE (Id, is_refund, Count, PersonsCount, Printed, Client_Name, Client_Id, Session_Id, Date, type);
END

-- Index لتحسين البحث حسب الفرع و حالة الاسترجاع
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_BranchId_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_BranchId_IsRefund
    ON dbo.tbl_SaleBills (BranchId, is_refund);
END

-- Index لتحسين البحث حسب الفرع والتاريخ و حالة الاسترجاع (تقارير يومية)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_BranchId_Date_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_BranchId_Date_IsRefund
    ON dbo.tbl_SaleBills (BranchId, [Date], is_refund);
END

-- Index لتحسين البحث في نطاق الوردية ونوع الطلب
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_SessionId_Type_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_SessionId_Type_IsRefund
    ON dbo.tbl_SaleBills (Session_Id, [type], is_refund);
END

-- Index لتحسين البحث حسب الفرع ونوع الطلب والتاريخ
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_BranchId_Type_Date_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_BranchId_Type_Date_IsRefund
    ON dbo.tbl_SaleBills (BranchId, [type], [Date], is_refund);
END

-- Index لتسريع البحث حسب نوع الطلب فقط (تقارير)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_Type_IsRefund'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_Type_IsRefund
    ON dbo.tbl_SaleBills ([type], is_refund);
END

-- Index لتحسين البحث في الفواتير النشطة (IsDone / IsDeleted)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_tbl_SaleBills_TableId_IsDone_IsDeleted'
      AND object_id = OBJECT_ID(N'dbo.tbl_SaleBills')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_SaleBills_TableId_IsDone_IsDeleted
    ON dbo.tbl_SaleBills (TableId, IsDone, IsDeleted);
END

-- لتسريع البحث حسب الجهاز والكاشير وحالة الجلسة
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_casher_sessions_Machine_Status_Casher'
      AND object_id = OBJECT_ID('dbo.tbl_casher_sessions')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_casher_sessions_Machine_Status_Casher
    ON dbo.tbl_casher_sessions (CacherMachineId, Status, Casher_Id)
    INCLUDE (Id, DateFrom);
END
-- لتسريع الربط مع tbl_casher_sessions
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_cashier_machines_Id'
      AND object_id = OBJECT_ID('dbo.tbl_cashier_machines')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_cashier_machines_Id
    ON dbo.tbl_cashier_machines (Id);
END

-- لتسريع الربط مع tbl_casher_sessions
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_users_Id'
      AND object_id = OBJECT_ID('dbo.tbl_users')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_tbl_users_Id
    ON dbo.tbl_users (Id);
END

";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[RoomDevices]')
                                          AND name = 'ImagePath'
                                 )
                                 begin
								 alter table RoomDevices
                                 add ImagePath nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"
                            IF NOT EXISTS (
                                SELECT 1 
                                FROM sys.indexes 
                                WHERE name = 'IX_tbl_CategoriesGroupItem_Category_Group' 
                                  AND object_id = OBJECT_ID('dbo.tbl_CategoriesGroupItem')
                            )
                            BEGIN
                                CREATE INDEX IX_tbl_CategoriesGroupItem_Category_Group
                                ON dbo.tbl_CategoriesGroupItem (CategoryId, GroupId)
                                INCLUDE (IsDeleted);
                            END;
                            
                            ";
            ExcuteNonQuery(Con, commandText);

           

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'IsPermanentlyDeleted'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add IsPermanentlyDeleted bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER TABLE tbl_sale_bill_transactions
                                ALTER COLUMN DiscountPercent decimal(33, 20);
                                
                              -- 1. Drop the index using the schema name
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SBT_Product_SaleBill' 
           AND object_id = OBJECT_ID('dbo.tbl_sale_bill_transactions'))
BEGIN
    DROP INDEX IX_SBT_Product_SaleBill ON dbo.tbl_sale_bill_transactions;
END


-- 2. Alter the column precision
ALTER TABLE dbo.tbl_sale_bill_transactions 
ALTER COLUMN Quantity decimal(33, 20);


-- 3. Recreate the index
-- Adjust the columns in brackets if 'Quantity' wasn't the only one!
CREATE INDEX IX_SBT_Product_SaleBill 
ON dbo.tbl_sale_bill_transactions (Quantity);

                                
                                ALTER TABLE tbl_SaleBills
                                ALTER COLUMN DiscountPercent decimal(33, 20);";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'BillNotes'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add BillNotes nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'Locale'
                                 )
                                 begin
								 alter table tbl_branches
                                 add Locale nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'ShowPriceAfterVat'
                                 )
                                 begin
								 alter table tbl_branches
                                 add ShowPriceAfterVat bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"UPDATE tbl_branches
SET Locale = N'مصري'
WHERE Locale IS NULL;
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"UPDATE ph
SET ph.IsDeleted = 1
FROM ClientPhones ph
INNER JOIN tbl_clients cl ON ph.ClientId = cl.Id
WHERE cl.IsDeleted = 1;

UPDATE ad
SET ad.IsDeleted = 1
FROM ClientAddresses ad
INNER JOIN tbl_clients cl ON ad.ClientId = cl.Id
WHERE cl.IsDeleted = 1;
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]') AND type in (N'U'))
BEGIN
CREATE TABLE [dbo].[tbl_given_salaries](
	[Id] [nvarchar](50) NOT NULL,
	[No] [int] NULL,
	[Value] [decimal](18, 2) NULL,
	[Date] [datetime] NULL,
	[BranchId] [int] NULL,
	[EmployeeId] [nvarchar](50) NULL,
	[SalaryId] [nvarchar](50) NULL,
	[UserId] [nvarchar](50) NULL,
	[SessionId] [nvarchar](50) NULL,
	[InsertDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[IsDeleted] [bit] NULL,
	[IsClosed] [bit] NULL,
	[CreatedDate] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[SyssLd] [datetime] NULL,
 CONSTRAINT [PK_tbl_given_salaries] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[SysK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_branches] FOREIGN KEY([BranchId], [SysK])
REFERENCES [dbo].[tbl_branches] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_branches]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_casher_sessions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_casher_sessions]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_employees] FOREIGN KEY([EmployeeId], [SysK])
REFERENCES [dbo].[tbl_employees] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_employees]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_employees]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_salary]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_salary] FOREIGN KEY([SalaryId], [SysK])
REFERENCES [dbo].[tbl_salary] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_salary]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_salary]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries]  WITH CHECK ADD  CONSTRAINT [FK_tbl_given_salaries_tbl_users] FOREIGN KEY([UserId], [SysK])
REFERENCES [dbo].[tbl_users] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_given_salaries_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_given_salaries]'))
ALTER TABLE [dbo].[tbl_given_salaries] CHECK CONSTRAINT [FK_tbl_given_salaries_tbl_users]

 ;";


            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]')
                                          AND name = 'GivenSalaryId'
                                 )
                                 begin
								 alter table tbl_employees_payments
                                 add GivenSalaryId nvarchar(50)  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'HavePayRoll'
                                 )
                                 begin
								 alter table tbl_branches
                                 add HavePayRoll bit  null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_given_salaries]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments]  WITH CHECK ADD  CONSTRAINT [FK_tbl_employees_payments_tbl_given_salaries] FOREIGN KEY([GivenSalaryId], [SysK])
REFERENCES [dbo].[tbl_given_salaries] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_employees_payments_tbl_given_salaries]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]'))
ALTER TABLE [dbo].[tbl_employees_payments] CHECK CONSTRAINT [FK_tbl_employees_payments_tbl_given_salaries]
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'IsDeliveryPrinter'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add IsDeliveryPrinter bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'AutoFinshSalaOreder'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add AutoFinshSalaOreder bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'Delivery_Printer_Name'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add Delivery_Printer_Name nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF OBJECT_ID('dbo.transactionsView', 'V') IS NOT NULL
BEGIN
    EXEC('
    ALTER VIEW dbo.transactionsView
    AS
    SELECT
        t.Id,
        t.No,
        t.Product_Id,
        p.Barcode,
        p.Name,
        p.Category_Id,
        c.category_name,
        CASE WHEN sb.is_refund = 1 THEN -1 * t.Quantity ELSE t.Quantity END AS Quantity,
        sb.is_refund,
        CASE WHEN sb.is_refund = 1 THEN -1 * t.TotalPrice ELSE t.TotalPrice END AS TotalPrice,
        t.UnitId,
        u.Name AS unit_name,
        u.ParentUnitId,
        u.QuantityFromParent AS tr_QuantityFromParent,
        t.UnitPrice,
        t.DiscountPercent,
        t.DiscountValue,
        CASE WHEN sb.is_refund = 1 THEN -1 * (t.UnitPrice * t.Quantity)
             ELSE (t.UnitPrice * t.Quantity)
        END AS TotalBeforeDiscount,
        t.sale_bill_Id,
        sb.Count,
        sb.Date,
        sb.Client_Id,
        sb.Client_Name,
        sb.Client_Phone,
        sb.BranchId,
        b.branch_name,
        sb.IsDeleted,
        sb.CountPerSession,
        sb.VatPercent,
        sb.DiscountValue AS BillDiscountValue,
        sb.YearCount,
        u2.QuantityFromParent AS item_QuantityFromParent,
        u2.Name AS item_UnitName
    FROM dbo.tbl_sale_bill_transactions AS t
    INNER JOIN dbo.tbl_SaleBills AS sb ON sb.Id = t.sale_bill_Id
    INNER JOIN dbo.tbl_product AS p ON p.Id = t.Product_Id
    INNER JOIN dbo.tbl_categories AS c ON c.Id = p.Category_Id
    INNER JOIN dbo.tbl_units AS u ON u.Id = t.UnitId
    INNER JOIN dbo.tbl_units AS u2 ON u2.Id = p.UnitId
    LEFT JOIN dbo.tbl_clients AS cl ON cl.Id = sb.Client_Id
    INNER JOIN dbo.tbl_branches AS b ON b.Id = sb.BranchId
    WHERE sb.IsDeleted = 0 OR sb.IsDeleted IS NULL
    ');
END
ELSE
BEGIN
    EXEC('
    CREATE VIEW dbo.transactionsView
    AS
    SELECT
        t.Id, t.No, t.Product_Id, p.Barcode, p.Name, p.Category_Id, c.category_name, CASE WHEN sb.is_refund = 1 THEN - 1 * t .Quantity ELSE t .Quantity END AS Quantity, sb.is_refund, 
                                                     CASE WHEN sb.is_refund = 1 THEN - 1 * t .TotalPrice ELSE t .TotalPrice END AS TotalPrice, t.UnitId, u.Name AS unit_name, u.ParentUnitId, u.QuantityFromParent AS tr_QuantityFromParent, t.UnitPrice, t.DiscountPercent, 
                                                     t.DiscountValue, CASE WHEN sb.is_refund = 1 THEN - 1 * (t .UnitPrice * t .Quantity) ELSE (t .UnitPrice * t .Quantity) END AS TotalBeforeDiscount, t.sale_bill_Id, sb.Count, sb.Date, sb.Client_Id, sb.Client_Name, sb.Client_Phone, 
                                                     sb.BranchId, b.branch_name, sb.IsDeleted, sb.CountPerSession, sb.VatPercent, sb.DiscountValue AS BillDiscountValue, sb.YearCount, u2.QuantityFromParent AS item_QuantityFromParent, u2.Name AS item_UnitName
                            FROM            dbo.tbl_sale_bill_transactions AS t INNER JOIN
                                                     dbo.tbl_SaleBills AS sb ON sb.Id = t.sale_bill_Id INNER JOIN
                                                     dbo.tbl_product AS p ON p.Id = t.Product_Id INNER JOIN
                                                     dbo.tbl_categories AS c ON c.Id = p.Category_Id INNER JOIN
                                                     dbo.tbl_units AS u ON u.Id = t.UnitId INNER JOIN
                                                     dbo.tbl_units AS u2 ON u2.Id = p.UnitId LEFT OUTER JOIN
                                                     dbo.tbl_clients AS cl ON cl.Id = sb.Client_Id INNER JOIN
                                                     dbo.tbl_branches AS b ON b.Id = sb.BranchId
                            WHERE        (sb.IsDeleted = 0) OR (sb.IsDeleted IS NULL)
    ');
END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_client_payments]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_client_payments
                                 add Notes nvarchar(Max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'TimeStartCurrentSession'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add TimeStartCurrentSession datetime null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'TotalMinutes'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add TotalMinutes decimal(18,2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'SafeNotes'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add SafeNotes nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'ExpencesId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add ExpencesId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'ClientPaymentId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add ClientPaymentId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'BoxInOutId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add BoxInOutId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            
            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'UserId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add UserId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
            
            commandText = @"
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_expences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_expences] FOREIGN KEY([ExpencesId], [SysK])
                            REFERENCES [dbo].[tbl_expences] ([Id], [SysK])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_expences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_expences]


                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_client_payments] FOREIGN KEY([ClientPaymentId], [SysK])
                            REFERENCES [dbo].[tbl_client_payments] ([Id], [SysK])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_client_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_client_payments]


                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_box_inout]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_box_inout] FOREIGN KEY([BoxInOutId], [SysK])
                            REFERENCES [dbo].[tbl_box_inout] ([Id], [SysK])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_box_inout]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_box_inout]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_users] FOREIGN KEY([UserId] , [SysK])
                            REFERENCES [dbo].[tbl_users] ([Id], [SysK])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_users]
                            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]')
                                          AND name = 'VatPercent'
                                 )
                                 begin
								 alter table tbl_Purchase_Bill_Transactions
                                 add VatPercent decimal(18,4) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]')
                                          AND name = 'VatValue'
                                 )
                                 begin
								 alter table tbl_Purchase_Bill_Transactions
                                 add VatValue decimal(18,4) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Purchase_Bill_Transactions]')
                                          AND name = 'TotalAfterVat'
                                 )
                                 begin
								 alter table tbl_Purchase_Bill_Transactions
                                 add TotalAfterVat decimal(18,4) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'EmpAdvencesId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add EmpAdvencesId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'EmpPaymentsId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add EmpPaymentsId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'SalariesId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add SalariesId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_employee_advences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_employee_advences] FOREIGN KEY([EmpAdvencesId], [SysK])
                            REFERENCES [dbo].[tbl_employee_advences] ([Id], [SysK])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_employee_advences]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_employee_advences]


                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_employees_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_employees_payments] FOREIGN KEY([EmpPaymentsId], [SysK])
                            REFERENCES [dbo].[tbl_employees_payments] ([Id], [SysK])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_employees_payments]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_employees_payments]


                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_given_salaries]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD  CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_given_salaries] FOREIGN KEY([SalariesId], [SysK])
                            REFERENCES [dbo].[tbl_given_salaries] ([Id], [SysK])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_given_salaries]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE [dbo].[tbl_MoneySafeTrxs] CHECK CONSTRAINT [FK_tbl_MoneySafeTrxs_tbl_given_salaries]
                            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'KidsAreaEndDate'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add KidsAreaEndDate datetime null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'EntertainmentTaxValue'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add EntertainmentTaxValue decimal(18, 2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'EntertainmentTaxPercent'
                                 )
                                 begin
								 alter table tbl_branches
                                 add EntertainmentTaxPercent decimal(18, 2) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_employees]')
                                          AND name = 'FPUserId'
                                 )
                                 begin
                                 alter table tbl_employees 
                                 add FPUserId nvarchar(max) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UseMoneySafeWhileSaleing'
                                 )
                                 begin
                                 alter table tbl_branches 
                                 add UseMoneySafeWhileSaleing bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MustUseMoneySafeForTrx'
                                 )
                                 begin
                                 alter table tbl_branches 
                                 add MustUseMoneySafeForTrx bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'IsManyMoneySafes'
                                 )
                                 begin
                                 alter table tbl_SaleBills 
                                 add IsManyMoneySafes bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"-- ================= Count Index =================
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_SaleBills_Branch_Refund_Count'
    AND object_id = OBJECT_ID('tbl_SaleBills')
)
CREATE NONCLUSTERED INDEX IX_SaleBills_Branch_Refund_Count
ON tbl_SaleBills (BranchId, is_refund, [Count] DESC);



-- ================= YearCount Index =================
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_SaleBills_Branch_Year_Refund'
    AND object_id = OBJECT_ID('tbl_SaleBills')
)
CREATE NONCLUSTERED INDEX IX_SaleBills_Branch_Year_Refund
ON tbl_SaleBills (BranchId, is_refund, [Date], YearCount DESC);



-- ================= Session + Type Index =================
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_SaleBills_Session_Type_Refund'
    AND object_id = OBJECT_ID('tbl_SaleBills')
)
CREATE NONCLUSTERED INDEX IX_SaleBills_Session_Type_Refund
ON tbl_SaleBills (Session_Id, type, is_refund, DailyCount DESC);



-- ================= Date Range Index =================
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_SaleBills_Branch_Date_Type_Refund'
    AND object_id = OBJECT_ID('tbl_SaleBills')
)
CREATE NONCLUSTERED INDEX IX_SaleBills_Branch_Date_Type_Refund
ON tbl_SaleBills (BranchId, [Date], type, is_refund, DailyCount DESC);

-- ================= tbl_stock_permissions =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_stock_permissions_ConstraintRowId_IsDeleted'
    AND object_id = OBJECT_ID('tbl_stock_permissions')
)
CREATE INDEX IX_tbl_stock_permissions_ConstraintRowId_IsDeleted
ON tbl_stock_permissions(ConstraintRowId, IsDeleted);


IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_stock_permissions_No'
    AND object_id = OBJECT_ID('tbl_stock_permissions')
)
CREATE INDEX IX_tbl_stock_permissions_No
ON tbl_stock_permissions([No]);


IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_stock_permissions_filter'
    AND object_id = OBJECT_ID('tbl_stock_permissions')
)
CREATE INDEX IX_tbl_stock_permissions_filter
ON tbl_stock_permissions (Id, store_id, date, IsDeleted);



-- ================= tbl_stock_permissions_info =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_stock_info_component_permission'
    AND object_id = OBJECT_ID('tbl_stock_permissions_info')
)
CREATE INDEX IX_stock_info_component_permission
ON tbl_stock_permissions_info (component_Id, Stock_Permission_id)
INCLUDE (stock_in, stock_out);



-- ================= tbl_sale_bill_transactions =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_sale_bill_transactions_bill_related_deleted'
    AND object_id = OBJECT_ID('tbl_sale_bill_transactions')
)
CREATE INDEX IX_tbl_sale_bill_transactions_bill_related_deleted
ON tbl_sale_bill_transactions (sale_bill_Id, RelatedTransactionId, IsDeleted);



-- ================= tbl_product_components =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_product_components_productid_deleted'
    AND object_id = OBJECT_ID('tbl_product_components')
)
CREATE INDEX IX_tbl_product_components_productid_deleted
ON tbl_product_components (Product_Id, IsDeleted);



-- ================= tbl_product =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_tbl_product_Id'
    AND object_id = OBJECT_ID('tbl_product')
)
CREATE INDEX IX_tbl_product_Id
ON tbl_product(Id);



-- ================= tbl_stock_open_balance =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_stock_open_balance_component_store'
    AND object_id = OBJECT_ID('tbl_stock_open_balance')
)
CREATE INDEX IX_stock_open_balance_component_store
ON tbl_stock_open_balance (ComponentId, StoreId)
INCLUDE (Quantity);



-- ================= tbl_purchase_bill_transactions =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_purchase_trx_component_bill'
    AND object_id = OBJECT_ID('tbl_Purchase_Bill_Transactions')
)
CREATE INDEX IX_purchase_trx_component_bill
ON tbl_Purchase_Bill_Transactions (Component_Id, Bill_Id)
INCLUDE (Quantity, UnitPrice, TotalPrice, UnitId, IsDeleted);



-- ================= tbl_purchase_bills =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_purchase_bills_date_only'
    AND object_id = OBJECT_ID('tbl_purchase_bills')
)
CREATE INDEX IX_purchase_bills_date_only
ON tbl_purchase_bills (Date, Id);



-- ================= tbl_units =================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_units_id'
    AND object_id = OBJECT_ID('tbl_units')
)
CREATE INDEX IX_units_id
ON tbl_units (Id)
INCLUDE (QuantityFromParent);
";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]')
                                          AND name = 'No'
                                 )
                                 begin
								 alter table tbl_MoneySafes
                                 add No int null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]')
                                          AND name = 'IsVisa'
                                 )
                                 begin
								 alter table tbl_MoneySafes
                                 add IsVisa bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]')
                                          AND name = 'IsDefault'
                                 )
                                 begin
								 alter table tbl_MoneySafes
                                 add IsDefault bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeConstraints]')
                                          AND name = 'NameEn'
                                 )
                                 begin
                                 alter table tbl_MoneySafeConstraints 
                                 add NameEn nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);
           
            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[Permissions]')
                                          AND name = 'NameEn'
                                 )
                                 begin
                                 alter table Permissions 
                                 add NameEn nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (SELECT 1 FROM sys.indexes 
                WHERE name = 'IX_SaleBills_Branch_Id' 
                AND object_id = OBJECT_ID('tbl_SaleBills'))
                CREATE NONCLUSTERED INDEX IX_SaleBills_Branch_Id
                ON tbl_SaleBills (BranchId, Id)
                INCLUDE (
                    Session_Id,
                    IsDone,
                    Count,
                    CountPerSession,
                    paymentTypeId,
                    type,
                    TableId,
                    Date,
                    DiscountPercent,
                    DiscountValue,
                    Service,
                    VatPercent,
                    VatValue,
                    ChargingCost,
                    RestPaid,
                    CashPaid,
                    VisaPaid,
                    IsManyMoneySafes,
                    EMenuBillId
                );
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes 
                WHERE name = 'IX_Tx_BillId_IsDeleted_No' 
                AND object_id = OBJECT_ID('tbl_sale_bill_transactions'))
                CREATE NONCLUSTERED INDEX IX_Tx_BillId_IsDeleted_No
                ON tbl_sale_bill_transactions (sale_bill_Id, IsDeleted, No)
                INCLUDE (
                    Product_Id,
                    ComponentId,
                    UnitId,
                    UnitPrice,
                    Quantity,
                    DiscountValue,
                    DiscountPercent,
                    TotalBeforeDiscont,
                    TotalPrice,
                    RelatedTransactionId,
                    Notes
                );
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes 
                WHERE name = 'IX_Tx_RelatedTransaction'
                AND object_id = OBJECT_ID('tbl_sale_bill_transactions'))
                CREATE NONCLUSTERED INDEX IX_Tx_RelatedTransaction
                ON tbl_sale_bill_transactions (RelatedTransactionId, IsDeleted)
                INCLUDE (Product_Id, Quantity, TotalPrice, UnitPrice, UnitId);
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes 
                WHERE name = 'IX_Component_Id'
                AND object_id = OBJECT_ID('tbl_component'))
                CREATE NONCLUSTERED INDEX IX_Component_Id
                ON tbl_component (Id)
                INCLUDE (Name);
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes 
                WHERE name = 'IX_Units_Id_Parent'
                AND object_id = OBJECT_ID('tbl_units'))
                CREATE NONCLUSTERED INDEX IX_Units_Id_Parent
                ON tbl_units (Id, ParentUnitId)
                INCLUDE (Name);
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes 
                WHERE name = 'IX_StockPermissions_Bill'
                AND object_id = OBJECT_ID('tbl_stock_permissions'))
                CREATE NONCLUSTERED INDEX IX_StockPermissions_Bill
                ON tbl_stock_permissions (ConstraintRowId, IsDeleted)
                INCLUDE (store_id);";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[View_PurchaseItems]
            AS
            
            SELECT
                dbo.tbl_product.Id,
                dbo.tbl_purchase_bills.SysK,
                dbo.tbl_product.No,
                dbo.tbl_product.Barcode,
                dbo.tbl_product.Name,
                dbo.tbl_product.PurchasePrice,
                dbo.tbl_product.Category_Id,
                dbo.tbl_categories.category_name,
                CASE
                    WHEN dbo.tbl_purchase_bills.Is_Refund = 1
                    THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * -1
                    ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity
                END AS Quantity,
            
                CASE
                    WHEN dbo.tbl_purchase_bills.Is_Refund = 1
                    THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * -1
                    ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice
                END AS TotalPrice,
            
                dbo.tbl_purchase_bills.ExternalBillNo,
                dbo.tbl_purchase_bills.Client_Id,
                dbo.tbl_purchase_bills.Is_Refund,
                dbo.tbl_purchase_bills.Session_Id,
                dbo.tbl_purchase_bills.casher_Id,
                dbo.tbl_purchase_bills.Branch_Id,

                dbo.tbl_purchase_bills.IsDeleted AS DeletedPurchaseBills,
                dbo.tbl_purchase_bills.Date,
                dbo.tbl_product.UnitId,
                dbo.tbl_units.Name AS ProductUnitName,
                dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit,
                tbl_units_1.Name AS PurchaseUnitName,
                tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit,
                dbo.tbl_Purchase_Bill_Transactions.UnitPrice,
                dbo.tbl_categories.MenuId,
                dbo.tbl_purchase_bills.IsDeleted,
                dbo.tbl_Purchase_Bill_Transactions.DiscountValue,
                dbo.tbl_casher_sessions.DateFrom AS StartSession

            FROM dbo.tbl_product
            
            INNER JOIN dbo.tbl_categories
                ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id
            
            INNER JOIN dbo.tbl_Purchase_Bill_Transactions
                ON dbo.tbl_product.Id =
                   dbo.tbl_Purchase_Bill_Transactions.ItemId
            
            INNER JOIN dbo.tbl_purchase_bills
                ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id =
                   dbo.tbl_purchase_bills.Id
            
            INNER JOIN dbo.tbl_units
                ON dbo.tbl_product.UnitId = dbo.tbl_units.Id
            
            INNER JOIN dbo.tbl_units AS tbl_units_1
                ON dbo.tbl_Purchase_Bill_Transactions.UnitId =
                   tbl_units_1.Id
            
            INNER JOIN dbo.tbl_casher_sessions
                ON dbo.tbl_purchase_bills.Session_Id =
                   dbo.tbl_casher_sessions.Id
            
            WHERE
                (dbo.tbl_purchase_bills.IsDeleted <> 1)
                OR
                (dbo.tbl_purchase_bills.IsDeleted IS NULL)
            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[transactionsView]
             AS
             
             SELECT
                 t.Id,
             	sb.SysK,
                 t.No,
                 t.Product_Id,
                 p.Barcode,
                 p.Name,
                 p.Category_Id,
                 c.category_name,
             
                 CASE
                     WHEN sb.is_refund = 1
                     THEN -1 * t.Quantity
                     ELSE t.Quantity
                 END AS Quantity,
             
                 sb.is_refund,
             
                 CASE
                     WHEN sb.is_refund = 1
                     THEN -1 * t.TotalPrice
                     ELSE t.TotalPrice
                 END AS TotalPrice,
             
                 t.UnitId,
                 u.Name AS unit_name,
                 u.ParentUnitId,
                 u.QuantityFromParent AS tr_QuantityFromParent,
                 t.UnitPrice,
             
                 t.DiscountPercent,
             
                 t.DiscountValue,
             
                 CASE
                     WHEN sb.is_refund = 1
                     THEN -1 * (t.UnitPrice * t.Quantity)
                     ELSE (t.UnitPrice * t.Quantity)
                 END AS TotalBeforeDiscount,
             
                 t.sale_bill_Id,
                 sb.Count,
                 sb.Date,
                 sb.Client_Id,
                 sb.Client_Name,
                 sb.Client_Phone,
                 sb.BranchId,
                 b.branch_name,
                 sb.IsDeleted,
                 sb.CountPerSession,
                 sb.VatPercent,
                 sb.DiscountValue AS BillDiscountValue,
                 sb.YearCount,
                 u2.QuantityFromParent AS item_QuantityFromParent,
                 u2.Name AS item_UnitName
             
             FROM dbo.tbl_sale_bill_transactions AS t
             
             INNER JOIN dbo.tbl_SaleBills AS sb
                 ON sb.Id = t.sale_bill_Id
             
             INNER JOIN dbo.tbl_product AS p
                 ON p.Id = t.Product_Id
             
             INNER JOIN dbo.tbl_categories AS c
                 ON c.Id = p.Category_Id
             
             INNER JOIN dbo.tbl_units AS u
                 ON u.Id = t.UnitId
             
             INNER JOIN dbo.tbl_units AS u2
                 ON u2.Id = p.UnitId
             
             LEFT OUTER JOIN dbo.tbl_clients AS cl
                 ON cl.Id = sb.Client_Id
             
             INNER JOIN dbo.tbl_branches AS b
                 ON b.Id = sb.BranchId
             
             WHERE
                 (sb.IsDeleted = 0)
                 OR
                 (sb.IsDeleted IS NULL)
            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[View_PurchasedComponets]
            AS
            
            SELECT
                dbo.tbl_component.Id,
                dbo.tbl_purchase_bills.SysK,
                dbo.tbl_component.No,
                dbo.tbl_component.Barcode,
                dbo.tbl_component.Name,
                dbo.tbl_component.PurchasePrice,
                dbo.tbl_component.CategoryId,
                dbo.tbl_ComponentCategories.Name AS CategoryName,

                CASE
                    WHEN dbo.tbl_purchase_bills.Is_Refund = 1
                    THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * -1
                    ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity
                END AS Quantity,
            
                CASE
                    WHEN dbo.tbl_purchase_bills.Is_Refund = 1
                    THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * -1
                    ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice
                END AS TotalPrice,
            
                dbo.tbl_purchase_bills.ExternalBillNo,
                dbo.tbl_purchase_bills.Client_Id,
                dbo.tbl_purchase_bills.Is_Refund,
                dbo.tbl_purchase_bills.Session_Id,
                dbo.tbl_purchase_bills.casher_Id,
                dbo.tbl_purchase_bills.Branch_Id,
                dbo.tbl_purchase_bills.IsDeleted AS IsDeletedComponentsBills,
                dbo.tbl_purchase_bills.Date,
                dbo.tbl_component.UnitId,
                dbo.tbl_units.Name AS ProductUnitName,
                dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit,
                tbl_units_1.Name AS PurchaseUnitName,
                tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit,
                dbo.tbl_Purchase_Bill_Transactions.UnitPrice,
                dbo.tbl_Purchase_Bill_Transactions.DiscountValue,
                dbo.tbl_casher_sessions.DateFrom AS StartSession
            
            FROM dbo.tbl_component
            
            INNER JOIN dbo.tbl_ComponentCategories
                ON dbo.tbl_component.CategoryId =
                   dbo.tbl_ComponentCategories.Id
            
            INNER JOIN dbo.tbl_Purchase_Bill_Transactions
                ON dbo.tbl_component.Id =
                   dbo.tbl_Purchase_Bill_Transactions.Component_Id
            
            INNER JOIN dbo.tbl_purchase_bills
                ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id =
                   dbo.tbl_purchase_bills.Id
            
            INNER JOIN dbo.tbl_units
                ON dbo.tbl_component.UnitId =
                   dbo.tbl_units.Id
            
            INNER JOIN dbo.tbl_units AS tbl_units_1
                ON dbo.tbl_Purchase_Bill_Transactions.UnitId =
                   tbl_units_1.Id
            
            INNER JOIN dbo.tbl_casher_sessions
                ON dbo.tbl_purchase_bills.Session_Id =
                   dbo.tbl_casher_sessions.Id
            
            WHERE
                (dbo.tbl_purchase_bills.IsDeleted <> 1)
                OR
                (dbo.tbl_purchase_bills.IsDeleted IS NULL)
            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'SafeTrx'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add SafeTrx nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'SecondarySafeId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add SecondarySafeId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_Company]')
                                          AND name = 'SessionKey'
                                 )
                                 begin
								 alter table tbl_Company
                                 add SessionKey nvarchar(MAX) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafes]')
                                          AND name = 'IsVisible'
                                 )
                                 begin
								 alter table tbl_MoneySafes
                                 add IsVisible bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[PermissionGroups]')
                                          AND name = 'NameEn'
                                 )
                                 begin
                                 alter table PermissionGroups 
                                 add NameEn nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MortalDetails]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[MortalDetails](
	                            [Id] [nvarchar](50) NOT NULL,
	                            [MortalId] [nvarchar](50) NOT NULL,
	                            [row_number] [int] NOT NULL,
	                            [current_balance] [decimal](18, 4) NULL,
	                            [MortalCount] [decimal](18, 4) NULL,
	                            [ComponentId] [nvarchar](50) NULL,
	                            [ProductId] [nvarchar](50) NULL,
	                            [CreatedDate] [datetime] NULL,
	                            [LastModifiedDate] [datetime] NULL,
	                            [LastActionUserId] [nvarchar](50) NULL,
	                            [CreatedUserId] [nvarchar](50) NULL,
	                            [SysK] [nvarchar](50) NOT NULL,
	                            [SyssLd] [datetime] NULL,
	                            [IsDeleted] [bit] NULL,
	                            [ItemPrice] [decimal](18, 4) NULL,
	                            [TotalPrice] [decimal](18, 4) NULL,
	                            [LastBalance] [decimal](18, 4) NULL,
                             CONSTRAINT [PK_MortalDetails] PRIMARY KEY CLUSTERED 
                            (
	                            [Id] ASC,									
							    [SysK] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END

                            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Mortals]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[Mortals](
	                            [Id] [nvarchar](50) NOT NULL,
	                            [number] [int] NOT NULL,
	                            [storeId] [nvarchar](50) NOT NULL,
	                            [date] [datetime] NOT NULL,
	                            [storeManager] [nvarchar](100) NULL,
	                            [branchManager] [nvarchar](100) NULL,
	                            [firstWittness] [nvarchar](100) NULL,
	                            [secondWitness] [nvarchar](100) NULL,
	                            [user_id] [nvarchar](50) NULL,
	                            [realDate] [date] NULL,
	                            [ExternalNumber] [int] NULL,
	                            [CreatedDate] [datetime] NULL,
	                            [LastModifiedDate] [datetime] NULL,
	                            [LastActionUserId] [nvarchar](50) NULL,
	                            [CreatedUserId] [nvarchar](50) NULL,
	                            [SysK] [nvarchar](50) NOT NULL,
	                            [SyssLd] [datetime] NULL,
	                            [IsDeleted] [bit] NULL,
                             CONSTRAINT [PK_Mortals] PRIMARY KEY CLUSTERED 
                            (
	                            [Id] ASC,									
								[SysK] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_Mortals]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails]  WITH CHECK ADD  CONSTRAINT [FK_MortalDetails_Mortals] FOREIGN KEY([MortalId], [SysK])
                            REFERENCES [dbo].[Mortals] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_Mortals]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails] CHECK CONSTRAINT [FK_MortalDetails_Mortals]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails]  WITH CHECK ADD  CONSTRAINT [FK_MortalDetails_tbl_component] FOREIGN KEY([ComponentId], [SysK])
                            REFERENCES [dbo].[tbl_component] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_component]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails] CHECK CONSTRAINT [FK_MortalDetails_tbl_component]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails]  WITH CHECK ADD  CONSTRAINT [FK_MortalDetails_tbl_product] FOREIGN KEY([ProductId], [SysK])
                            REFERENCES [dbo].[tbl_product] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_MortalDetails_tbl_product]') AND parent_object_id = OBJECT_ID(N'[dbo].[MortalDetails]'))
                            ALTER TABLE [dbo].[MortalDetails] CHECK CONSTRAINT [FK_MortalDetails_tbl_product]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals]  WITH CHECK ADD  CONSTRAINT [FK_Mortals_tbl_stores] FOREIGN KEY([storeId], [SysK])
                            REFERENCES [dbo].[tbl_stores] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_stores]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals] CHECK CONSTRAINT [FK_Mortals_tbl_stores]

                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals]  WITH CHECK ADD  CONSTRAINT [FK_Mortals_tbl_users] FOREIGN KEY([user_id], [SysK])
                            REFERENCES [dbo].[tbl_users] ([Id], [SysK])

                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_users]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE [dbo].[Mortals] CHECK CONSTRAINT [FK_Mortals_tbl_users]";
            ExcuteNonQuery(Con, commandText);

            commandText = @"
                            IF EXISTS (
                                SELECT *
                                FROM sys.columns
                                WHERE object_id = OBJECT_ID(N'[dbo].[tbl_employees_payments]')
                                  AND name = 'Date'
                                  AND system_type_id = 40 
                            )
                            BEGIN
                                ALTER TABLE tbl_employees_payments
                                ALTER COLUMN [Date] datetime NULL;
                            END";
            ExcuteNonQuery(Con, commandText);

            commandText = @"
                            ALTER TABLE tbl_inventory_details
                            ALTER COLUMN current_balance decimal(18,4) NULL;
                            
                            ALTER TABLE tbl_inventory_details
                            ALTER COLUMN real_balance decimal(18,4) NULL;
                            
                            ALTER TABLE tbl_inventory_details
                            ALTER COLUMN increase decimal(18,4) NULL;
                            
                            ALTER TABLE tbl_inventory_details
                            ALTER COLUMN decrease decimal(18,4) NULL;
                            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_constraint_types]')
                                          AND name = 'NameEn'
                                 )
                                 begin
                                 alter table tbl_constraint_types 
                                 add NameEn nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UseOneSession'
                                 )
                                 begin
								 alter table tbl_branches
                                 add UseOneSession bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'MustUseMoneySafeForTrx'
                                 )
                                 begin
								 alter table tbl_branches
                                 add MustUseMoneySafeForTrx bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UseMoneySafeWhileSaleing'
                                 )
                                 begin
								 alter table tbl_branches
                                 add UseMoneySafeWhileSaleing bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]')
                                          AND name = 'UseNumbersForNotes'
                                 )
                                 begin
								 alter table tbl_branches
                                 add UseNumbersForNotes bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT *
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[Permissions]')
                                          AND name = 'OrderNo'
                                 )
                                 begin
								 alter table Permissions
                                 add OrderNo int null;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'IsVisa'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add IsVisa bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'IsCashVisa'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add IsCashVisa bit null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'DefaultMainSafeId'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add DefaultMainSafeId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'DefaultInstaSafeId'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add DefaultInstaSafeId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'DefaultVodafoneCashSafeId'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add DefaultVodafoneCashSafeId nvarchar(50) null;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS(SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_SaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs] WITH CHECK ADD CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_SaleBills] FOREIGN KEY([BillId], [SysK])
REFERENCES[dbo].[tbl_SaleBills]
        ([Id], [SysK])

IF EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_SaleBills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
ALTER TABLE[dbo].[tbl_MoneySafeTrxs]
        CHECK CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_SaleBills]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cashier_machines_tbl_MoneySafes] FOREIGN KEY([DefaultMainSafeId], [SysK])
REFERENCES [dbo].[tbl_MoneySafes] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_MoneySafes]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines] CHECK CONSTRAINT [FK_tbl_cashier_machines_tbl_MoneySafes]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_MoneySafes1]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cashier_machines_tbl_MoneySafes1] FOREIGN KEY([DefaultInstaSafeId], [SysK])
REFERENCES [dbo].[tbl_MoneySafes] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_MoneySafes1]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines] CHECK CONSTRAINT [FK_tbl_cashier_machines_tbl_MoneySafes1]

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_MoneySafes2]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines]  WITH CHECK ADD  CONSTRAINT [FK_tbl_cashier_machines_tbl_MoneySafes2] FOREIGN KEY([DefaultVodafoneCashSafeId], [SysK])
REFERENCES [dbo].[tbl_MoneySafes] ([Id], [SysK])

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_cashier_machines_tbl_MoneySafes2]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]'))
ALTER TABLE [dbo].[tbl_cashier_machines] CHECK CONSTRAINT [FK_tbl_cashier_machines_tbl_MoneySafes2]

";
            ExcuteNonQuery(Con, commandText);

             commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'Bill_Paid'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add Bill_Paid decimal(18, 4) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

             commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]')
                                          AND name = 'Bill_Rest'
                                 )
                                 begin
								 alter table tbl_SaleBills
                                 add Bill_Rest decimal(18, 4) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'PurchaseBillId'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add PurchaseBillId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @" IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_MoneySafeTrxs_tbl_purchase_bills]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            ALTER TABLE[dbo].[tbl_MoneySafeTrxs]  WITH CHECK ADD CONSTRAINT[FK_tbl_MoneySafeTrxs_tbl_purchase_bills] FOREIGN KEY([PurchaseBillId], [SysK])
                            REFERENCES[dbo].[tbl_purchase_bills]([Id], [SysK])";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]')
                                          AND name = 'paymentTypeId'
                                 )
                                 begin
								 alter table tbl_purchase_bills
                                 add paymentTypeId nvarchar(50) null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_sale_bill_transactions]')
                                          AND name = 'IsPermanentlyDeleted'
                                 )
                                 begin
								 alter table tbl_sale_bill_transactions
                                 add IsPermanentlyDeleted bit null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'IsPermanentlyDeleted'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add IsPermanentlyDeleted bit null ;
                                 end";

            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_box_inout]')
                                          AND name = 'IsPermanentlyDeleted'
                                 )
                                 begin
								 alter table tbl_box_inout
                                 add IsPermanentlyDeleted bit null ;
                                 end";
            ExcuteNonQuery(Con, commandText);


            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]')
                                          AND name = 'PreVodafoneCashBalance'
                                 )
                                 begin
								 alter table tbl_casher_sessions
                                 add PreVodafoneCashBalance money null ;
                                 end";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]')
                                          AND name = 'PreInstaPayBalance'
                                 )
                                 begin
								 alter table tbl_casher_sessions
                                 add PreInstaPayBalance money null ;
                                 end";
            ExcuteNonQuery(Con, commandText);
            
            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_casher_sessions]')
                                          AND name = 'PreMainSafeBalance'
                                 )
                                 begin
								 alter table tbl_casher_sessions
                                 add PreMainSafeBalance money null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF  NOT EXISTS (SELECT * FROM sys.objects 
                            WHERE object_id = OBJECT_ID(N'[dbo].[VendorsDiscounts]') AND type in (N'U'))
                            Begin
                            CREATE TABLE [dbo].[VendorsDiscounts](
	                            [Id] [nvarchar](50) NOT NULL,
								[SysK] [nvarchar](50) NOT NULL,
	                            [VendorId] [nvarchar](50) NOT NULL,
	                            [ClientPaymentId] [nvarchar](50) NULL,
								[SessionId] [nvarchar](50) NOT NULL,
	                            [BranchId] [int] NOT NULL,
	                            [UserId] [nvarchar](50) NOT NULL,
								[No] [int] NULL,
	                            [Date] [datetime] NOT NULL,
	                            [Notes] [nvarchar](max) NULL,
	                            [Value] [decimal](18, 2) NOT NULL,
								[InsertDate] [datetime] NULL,
								[LastModifiedDate] [datetime] NULL,
								[IsDeleted] [bit] NULL,
								[CreatedDate] [datetime] NULL,
	                            [LastActionUserId] [nvarchar](50) NULL,
	                            [CreatedUserId] [nvarchar](50) NULL,
	                            [SyssLd] [datetime] NULL,
	                            
                             CONSTRAINT [PK_VendorsDiscounts] PRIMARY KEY CLUSTERED 
                            (
	                            [Id] ASC,
								[SysK] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

                            ALTER TABLE [dbo].[VendorsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_VendorsDiscounts_tbl_casher_sessions] FOREIGN KEY([SessionId], [SysK])
                            REFERENCES [dbo].[tbl_casher_sessions] ([Id], [SysK])
                            ALTER TABLE [dbo].[VendorsDiscounts] CHECK CONSTRAINT [FK_VendorsDiscounts_tbl_casher_sessions]

						    ALTER TABLE [dbo].[VendorsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_VendorsDiscounts_tbl_client_payments] FOREIGN KEY([ClientPaymentId], [SysK])
                            REFERENCES [dbo].[tbl_client_payments] ([Id], [SysK])
                            ALTER TABLE [dbo].[VendorsDiscounts] CHECK CONSTRAINT [FK_VendorsDiscounts_tbl_client_payments]

							ALTER TABLE [dbo].[VendorsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_VendorsDiscounts_tbl_branches] FOREIGN KEY([BranchId], [SysK])
                            REFERENCES [dbo].[tbl_branches] ([Id], [SysK])
                            ALTER TABLE [dbo].[VendorsDiscounts] CHECK CONSTRAINT [FK_VendorsDiscounts_tbl_branches]

                            ALTER TABLE [dbo].[VendorsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_VendorsDiscounts_tbl_clients] FOREIGN KEY([VendorId], [SysK])
                            REFERENCES [dbo].[tbl_clients] ([Id], [SysK])
                            ALTER TABLE [dbo].[VendorsDiscounts] CHECK CONSTRAINT [FK_VendorsDiscounts_tbl_clients]

                            ALTER TABLE [dbo].[VendorsDiscounts]  WITH CHECK ADD  CONSTRAINT [FK_VendorsDiscounts_tbl_users] FOREIGN KEY([UserId], [SysK])
                            REFERENCES [dbo].[tbl_users] ([Id], [SysK])
                            ALTER TABLE [dbo].[VendorsDiscounts] CHECK CONSTRAINT [FK_VendorsDiscounts_tbl_users]
                            end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_expences]')
                                          AND name = 'BranchId'
                                 )
                                 begin
								 alter table tbl_expences
                                 add BranchId int null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @" IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_expences_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_expences]'))
                            ALTER TABLE[dbo].[tbl_expences]  WITH CHECK ADD CONSTRAINT[FK_tbl_expences_tbl_branches] FOREIGN KEY([BranchId], [SysK])
                            REFERENCES[dbo].[tbl_branches]([Id], [SysK])";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[Mortals]')
                                          AND name = 'BranchId'
                                 )
                                 begin
								 alter table Mortals
                                 add BranchId int null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @" IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Mortals_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[Mortals]'))
                            ALTER TABLE[dbo].[Mortals]  WITH CHECK ADD CONSTRAINT[FK_Mortals_tbl_branches] FOREIGN KEY([BranchId], [SysK])
                            REFERENCES[dbo].[tbl_branches]([Id], [SysK])";

            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[View_PurchaseItems]
            AS
            SELECT
                dbo.tbl_product.Id,
                dbo.tbl_purchase_bills.SysK,
                dbo.tbl_product.No,
                dbo.tbl_product.Barcode,
                dbo.tbl_product.Name,
                dbo.tbl_product.PurchasePrice,
                dbo.tbl_product.Category_Id,
                dbo.tbl_categories.category_name,
                CASE
                    WHEN dbo.tbl_purchase_bills.Is_Refund = 1
                    THEN dbo.tbl_Purchase_Bill_Transactions.Quantity * -1
                    ELSE dbo.tbl_Purchase_Bill_Transactions.Quantity
                END AS Quantity,
            
                CASE
                    WHEN dbo.tbl_purchase_bills.Is_Refund = 1
                    THEN dbo.tbl_Purchase_Bill_Transactions.TotalPrice * -1
                    ELSE dbo.tbl_Purchase_Bill_Transactions.TotalPrice
                END AS TotalPrice,
            
                dbo.tbl_purchase_bills.ExternalBillNo,
                dbo.tbl_purchase_bills.Client_Id,
                dbo.tbl_purchase_bills.Is_Refund,
                dbo.tbl_purchase_bills.Session_Id,
                dbo.tbl_purchase_bills.casher_Id,
                dbo.tbl_purchase_bills.Branch_Id,

                dbo.tbl_purchase_bills.IsDeleted AS DeletedPurchaseBills,
                dbo.tbl_purchase_bills.Date,
                dbo.tbl_product.UnitId,
                dbo.tbl_units.Name AS ProductUnitName,
                dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit,
                tbl_units_1.Name AS PurchaseUnitName,
                tbl_units_1.QuantityFromParent AS QuantityFromParentForPurchaseUnit,
                dbo.tbl_Purchase_Bill_Transactions.UnitPrice,
                dbo.tbl_categories.MenuId,
                dbo.tbl_purchase_bills.IsDeleted,
                dbo.tbl_Purchase_Bill_Transactions.DiscountValue,
                dbo.tbl_casher_sessions.DateFrom AS StartSession, 
                dbo.tbl_purchase_bills.Store_Id

            FROM dbo.tbl_product
            
            INNER JOIN dbo.tbl_categories
                ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id
            
            INNER JOIN dbo.tbl_Purchase_Bill_Transactions
                ON dbo.tbl_product.Id =
                   dbo.tbl_Purchase_Bill_Transactions.ItemId
            
            INNER JOIN dbo.tbl_purchase_bills
                ON dbo.tbl_Purchase_Bill_Transactions.Bill_Id =
                   dbo.tbl_purchase_bills.Id
            
            INNER JOIN dbo.tbl_units
                ON dbo.tbl_product.UnitId = dbo.tbl_units.Id
            
            INNER JOIN dbo.tbl_units AS tbl_units_1
                ON dbo.tbl_Purchase_Bill_Transactions.UnitId =
                   tbl_units_1.Id
            
            INNER JOIN dbo.tbl_casher_sessions
                ON dbo.tbl_purchase_bills.Session_Id =
                   dbo.tbl_casher_sessions.Id
            
            WHERE
                (dbo.tbl_purchase_bills.IsDeleted <> 1)
                OR
                (dbo.tbl_purchase_bills.IsDeleted IS NULL)
            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"ALTER VIEW [dbo].[View_SoldItems]
            AS
            SELECT        
                dbo.tbl_SaleBills.SysK,
                dbo.tbl_product.Id, 
                dbo.tbl_product.No, 
                dbo.tbl_product.Barcode, 
                dbo.tbl_product.Name, 
                dbo.tbl_product.PriceList, 
                dbo.tbl_product.Category_Id, 
                dbo.tbl_categories.category_name, 
            
                CASE WHEN dbo.tbl_SaleBills.is_refund = 1 
                     THEN dbo.tbl_sale_bill_transactions.Quantity * -1 
                     ELSE dbo.tbl_sale_bill_transactions.Quantity 
                END AS Quantity, 
            
                CASE WHEN dbo.tbl_SaleBills.is_refund = 1 
                     THEN dbo.tbl_sale_bill_transactions.TotalPrice * -1 
                     ELSE dbo.tbl_sale_bill_transactions.TotalPrice 
                END AS TotalPrice, 
            
                dbo.tbl_SaleBills.Count, 
                dbo.tbl_SaleBills.Client_Id, 
                dbo.tbl_SaleBills.type, 
                dbo.tbl_SaleBills.is_refund, 
                dbo.tbl_SaleBills.Session_Id, 
                dbo.tbl_SaleBills.User_Id, 
                dbo.tbl_SaleBills.SalaCaptinId, 
                dbo.tbl_SaleBills.DeliveryManId, 
                dbo.tbl_SaleBills.BranchId, 
                dbo.tbl_SaleBills.IsDeleted, 
                dbo.tbl_SaleBills.TableId, 
                dbo.tbl_SaleBills.DailyCount, 
                dbo.tbl_SaleBills.YearCount, 
                dbo.tbl_SaleBills.Is_Cash, 
                dbo.tbl_SaleBills.Date, 
            
                dbo.tbl_product.UnitId, 
                dbo.tbl_units.Name AS ProductUnitName, 
                dbo.tbl_units.QuantityFromParent AS QuantityFromParentForProductUnit, 
            
                tbl_units_1.Name AS SoldUnitName, 
                tbl_units_1.QuantityFromParent AS QuantityFromParentForSoldUnit, 
            
                dbo.tbl_sale_bill_transactions.TotalCost, 
                dbo.tbl_sale_bill_transactions.UnitCost, 
                dbo.tbl_categories.MenuId, 
                dbo.tbl_SaleBills.IsDone, 
                dbo.tbl_sale_bill_transactions.DiscountValue, 
                dbo.tbl_casher_sessions.DateFrom AS StartSession,
            	dbo.tbl_stock_permissions.store_id AS StoreId
            
            FROM dbo.tbl_product
            
            LEFT JOIN dbo.tbl_categories 
                ON dbo.tbl_product.Category_Id = dbo.tbl_categories.Id
                AND dbo.tbl_categories.SysK = dbo.tbl_product.SysK
            
            INNER JOIN dbo.tbl_sale_bill_transactions 
                ON dbo.tbl_product.Id = dbo.tbl_sale_bill_transactions.Product_Id
                AND dbo.tbl_sale_bill_transactions.SysK = dbo.tbl_product.SysK
            
            INNER JOIN dbo.tbl_SaleBills 
                ON dbo.tbl_sale_bill_transactions.sale_bill_Id = dbo.tbl_SaleBills.Id
                AND dbo.tbl_SaleBills.SysK = dbo.tbl_sale_bill_transactions.SysK
            
            LEFT JOIN dbo.tbl_stock_permissions 
                ON dbo.tbl_stock_permissions.ConstraintRowId = dbo.tbl_SaleBills.Id
                AND dbo.tbl_stock_permissions.SysK = dbo.tbl_SaleBills.SysK
                AND (dbo.tbl_stock_permissions.IsDeleted <> 1 OR dbo.tbl_stock_permissions.IsDeleted IS NULL)
            
            INNER JOIN dbo.tbl_units 
                ON dbo.tbl_product.UnitId = dbo.tbl_units.Id
                AND dbo.tbl_units.SysK = dbo.tbl_product.SysK
            
            INNER JOIN dbo.tbl_units AS tbl_units_1 
                ON dbo.tbl_sale_bill_transactions.UnitId = tbl_units_1.Id
                AND tbl_units_1.SysK = dbo.tbl_sale_bill_transactions.SysK
            
            INNER JOIN dbo.tbl_casher_sessions 
                ON dbo.tbl_SaleBills.Session_Id = dbo.tbl_casher_sessions.Id
                AND dbo.tbl_casher_sessions.SysK = dbo.tbl_SaleBills.SysK
            
            WHERE 
                (dbo.tbl_SaleBills.IsDeleted <> 1 OR dbo.tbl_SaleBills.IsDeleted IS NULL)
                AND (dbo.tbl_sale_bill_transactions.IsDeleted <> 1 OR dbo.tbl_sale_bill_transactions.IsDeleted IS NULL)
                AND (dbo.tbl_product.IsDeleted <> 1 OR dbo.tbl_product.IsDeleted IS NULL)
                AND (dbo.tbl_categories.IsDeleted <> 1 OR dbo.tbl_categories.IsDeleted IS NULL)
                AND (dbo.tbl_units.IsDeleted <> 1 OR dbo.tbl_units.IsDeleted IS NULL)
                AND (tbl_units_1.IsDeleted <> 1 OR tbl_units_1.IsDeleted IS NULL)
                AND (dbo.tbl_casher_sessions.IsDeleted <> 1 OR dbo.tbl_casher_sessions.IsDeleted IS NULL);";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[ViewSoldItemsCache]')
                                          AND name = 'StoreId'
                                 )
                                 begin
								 alter table ViewSoldItemsCache
                                 add StoreId nvarchar(50) null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @" IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SalaCaptain_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SalaCaptain]'))
                            ALTER TABLE[dbo].[tbl_SalaCaptain]  WITH CHECK ADD CONSTRAINT[FK_tbl_SalaCaptain_tbl_branches] FOREIGN KEY([BranchId], [SysK])
                            REFERENCES[dbo].[tbl_branches]([Id], [SysK])

                            IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_deliverymen_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_deliverymen]'))
                            ALTER TABLE[dbo].[tbl_deliverymen]  WITH CHECK ADD CONSTRAINT[FK_tbl_deliverymen_tbl_branches] FOREIGN KEY([BranchId], [SysK])
                            REFERENCES[dbo].[tbl_branches]([Id], [SysK])";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[ViewSalesTransactionsProfits]'))
                EXEC dbo.sp_executesql @statement = N'CREATE VIEW [dbo].[ViewSalesTransactionsProfits]
                AS
                SELECT 
                    t.Id,
                    t.SysK,
                    t.sale_bill_Id AS BillId,
                    CASE WHEN b.is_refund = 1 THEN ''4'' ELSE ''2'' END AS BillType,
                    b.Date AS BillDate,
                    b.BranchId,
                    b.User_Id AS UserId,
                    b.Session_Id,
                    t.Product_Id AS ItemId,
                    t.ComponentId,
                    COALESCE(p.Name, c.Name) AS Name,
                    t.Quantity,
                    t.UnitId,
                    t.UnitPrice,
                    t.TotalPrice,
                    t.UnitCost,
                    t.TotalCost,
                    CAST(ISNULL(t.TotalCost, 0) AS decimal(18,2)) AS TotalPurchasePrice,
                    CAST(ISNULL(t.TotalPrice, 0) - ISNULL(t.TotalCost, 0) AS decimal(18,2)) AS Profit
                FROM tbl_sale_bill_transactions t
                INNER JOIN tbl_SaleBills b ON b.Id = t.sale_bill_Id AND b.SysK = t.SysK 
                LEFT JOIN tbl_product p ON p.Id = t.Product_Id AND p.SysK = t.SysK
                LEFT JOIN tbl_component c ON c.Id = t.ComponentId AND c.SysK = t.SysK
                WHERE (t.IsDeleted IS NULL OR t.IsDeleted = 0) AND (b.IsDeleted IS NULL OR b.IsDeleted = 0)

                UNION ALL

                SELECT 
                    t.Id,
                    t.SysK,
                    t.Bill_Id,
                    CASE WHEN b.Is_Refund = 1 THEN ''3'' ELSE ''1'' END,
                    b.Date,
                    b.Branch_Id,
                    b.casher_Id,
                    b.Session_Id,
                    t.ItemId,
                    t.Component_Id,
                    COALESCE(p.Name, c.Name),
                    t.Quantity,
                    t.UnitId,
                    t.UnitPrice,
                    t.TotalPrice,
                    t.UnitPrice AS UnitCost,
                    t.Quantity * t.UnitPrice AS TotalCost,
                    CAST(ISNULL(t.Quantity * t.UnitPrice, 0) AS decimal(18,2)) AS TotalPurchasePrice,
                    CAST(0 AS decimal(18,2)) AS Profit
                FROM tbl_Purchase_Bill_Transactions t
                INNER JOIN tbl_purchase_bills b ON b.Id = t.Bill_Id AND b.SysK = t.SysK
                LEFT JOIN tbl_product p ON p.Id = t.ItemId AND p.SysK = t.SysK
                LEFT JOIN tbl_component c ON c.Id = t.Component_Id AND c.SysK = t.SysK
                WHERE (t.IsDeleted IS NULL OR t.IsDeleted = 0) AND (b.IsDeleted IS NULL OR b.IsDeleted = 0)
                '";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_cashier_machines]')
                                          AND name = 'SyncEnabled'
                                 )
                                 begin
								 alter table tbl_cashier_machines
                                 add SyncEnabled bit null ;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @" IF NOT EXISTS(SELECT* FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBills_tbl_branches]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBills]'))
                            ALTER TABLE[dbo].[tbl_SaleBills]  WITH CHECK ADD CONSTRAINT[FK_tbl_SaleBills_tbl_branches] FOREIGN KEY([BranchId], [SysK])
                            REFERENCES[dbo].[tbl_branches]([Id], [SysK])";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_purchase_bills]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_purchase_bills
                                 add Notes nvarchar(4000) null;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                                 SELECT*
                                 FROM   sys.columns
                                 WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]')
                                          AND name = 'Notes'
                                 )
                                 begin
								 alter table tbl_MoneySafeTrxs
                                 add AssetId nvarchar(50) null;
                                 end";

            ExcuteNonQuery(Con, commandText);

            commandText = @"
                            -- =============================================
                            -- 1. جدول تصنيفات الأصول
                            -- =============================================
                            IF NOT EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[AssetCategories]'))
                            BEGIN
                                CREATE TABLE [dbo].[AssetCategories] (
                                    [Id] NVARCHAR(50) NOT NULL,
                                    [SysK] NVARCHAR(50) NOT NULL,
                                    [CategoryCode] NVARCHAR(50) NULL,
                                    [CategoryName] NVARCHAR(150) NOT NULL,
                                    [DefaultDepreciationRate] DECIMAL(5, 2) NOT NULL DEFAULT 0,
                                    [DefaultLifeMonths] INT NOT NULL DEFAULT 0,
                                    [DepreciationMethod] INT NOT NULL DEFAULT 1,
                                    [Notes] NVARCHAR(MAX) NULL,
                                    [IsDeleted] BIT NOT NULL DEFAULT 0,
                                    [InsertDate] DATETIME NULL,
                                    [LastModifiedDate] DATETIME NULL,
                                    [CreatedDate] DATETIME NULL,
                                    [LastActionUserId] NVARCHAR(50) NULL,
                                    [CreatedUserId] NVARCHAR(50) NULL,
                                    [SyssLd] DATETIME NULL,
                                    CONSTRAINT [PK_AssetCategories] PRIMARY KEY CLUSTERED ([Id], [SysK])
                                );
                            END
                            
                            -- =============================================
                            -- 2. جدول الأصول الأساسي
                            -- =============================================
                            IF NOT EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[Assets]'))
                            BEGIN
                                CREATE TABLE [dbo].[Assets] (
                                    [Id] NVARCHAR(50) NOT NULL,
                                    [SysK] NVARCHAR(50) NOT NULL,
                                    [AssetCode] NVARCHAR(50) NOT NULL,
                                    [AssetName] NVARCHAR(200) NOT NULL,
                                    [CategoryId] NVARCHAR(50) NOT NULL,
                                    [BranchId] INT NULL,
                                    [CustodianEmployeeId] NVARCHAR(50) NULL,
                                    [PurchaseDate] DATETIME NOT NULL,
                                    [ServiceStartDate] DATETIME NOT NULL,
                                    [PurchaseCost] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [AdditionalCosts] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [TotalCost] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [SalvageValue] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [DepreciationRate] DECIMAL(5, 2) NOT NULL DEFAULT 0,
                                    [LifeMonths] INT NOT NULL DEFAULT 0,
                                    [DepreciationMethod] INT NOT NULL DEFAULT 1,
                                    [Status] INT NOT NULL DEFAULT 1,
                                    [Notes] NVARCHAR(MAX) NULL,
                                    [IsDeleted] BIT NOT NULL DEFAULT 0,
                                    [InsertDate] DATETIME NULL,
                                    [LastModifiedDate] DATETIME NULL,
                                    [CreatedDate] DATETIME NULL,
                                    [LastActionUserId] NVARCHAR(50) NULL,
                                    [CreatedUserId] NVARCHAR(50) NULL,
                                    [SyssLd] DATETIME NULL,
                                    CONSTRAINT [PK_Assets] PRIMARY KEY CLUSTERED ([Id], [SysK])
                                );
                            END
                            
                            -- =============================================
                            -- 3. جدول قيود الإهلاك الدورية
                            -- =============================================
                            IF NOT EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[AssetDepreciationEntries]'))
                            BEGIN
                                CREATE TABLE [dbo].[AssetDepreciationEntries] (
                                    [Id] NVARCHAR(50) NOT NULL,
                                    [SysK] NVARCHAR(50) NOT NULL,
                                    [AssetId] NVARCHAR(50) NOT NULL,
                                    [PeriodYear] INT NOT NULL,
                                    [PeriodMonth] INT NOT NULL,
                                    [DepreciationAmount] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [AccumulatedDepreciation] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [NetBookValue] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [IsPosted] BIT NOT NULL DEFAULT 0,
                                    [Notes] NVARCHAR(MAX) NULL,
                                    [IsDeleted] BIT NOT NULL DEFAULT 0,
                                    [InsertDate] DATETIME NULL,
                                    [LastModifiedDate] DATETIME NULL,
                                    [CreatedDate] DATETIME NULL,
                                    [LastActionUserId] NVARCHAR(50) NULL,
                                    [CreatedUserId] NVARCHAR(50) NULL,
                                    [SyssLd] DATETIME NULL,
                                    CONSTRAINT [PK_AssetDepreciationEntries] PRIMARY KEY CLUSTERED ([Id], [SysK])
                                );
                            END
                            
                            -- =============================================
                            -- 4. جدول استبعاد وتخريد الأصول
                            -- =============================================
                            IF NOT EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[AssetDisposals]'))
                            BEGIN
                                CREATE TABLE [dbo].[AssetDisposals] (
                                    [Id] NVARCHAR(50) NOT NULL,
                                    [SysK] NVARCHAR(50) NOT NULL,
                                    [AssetId] NVARCHAR(50) NOT NULL,
                                    [DisposalDate] DATETIME NOT NULL,
                                    [DisposalType] INT NOT NULL DEFAULT 1,
                                    [SaleAmount] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [CostAtDisposal] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [AccumulatedDepAtDisposal] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [NetBookValueAtDisposal] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [GainOrLoss] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [Notes] NVARCHAR(MAX) NULL,
                                    [IsDeleted] BIT NOT NULL DEFAULT 0,
                                    [InsertDate] DATETIME NULL,
                                    [LastModifiedDate] DATETIME NULL,
                                    [CreatedDate] DATETIME NULL,
                                    [LastActionUserId] NVARCHAR(50) NULL,
                                    [CreatedUserId] NVARCHAR(50) NULL,
                                    [SyssLd] DATETIME NULL,
                                    CONSTRAINT [PK_AssetDisposals] PRIMARY KEY CLUSTERED ([Id], [SysK])
                                );
                            END
                            
                            -- =============================================
                            -- 5. إضافة عمود AssetId لجدول الخزينة لو مش موجود
                            -- =============================================
                            IF EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            BEGIN
                                IF NOT EXISTS (
                                    SELECT * FROM sys.columns 
                                    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]') AND name = 'AssetId'
                                )
                                BEGIN
                                    ALTER TABLE [dbo].[tbl_MoneySafeTrxs] ADD [AssetId] NVARCHAR(50) NULL;
                                END
                            END
                            
                            -- =============================================
                            -- 6. العلاقات (Foreign Keys المركبة مع SysK)
                            -- =============================================
                            
                            -- علاقة جدول الأصول بالتصنيفات
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Assets_AssetCategories')
                            BEGIN
                                ALTER TABLE [dbo].[Assets] WITH CHECK 
                                ADD CONSTRAINT [FK_Assets_AssetCategories] FOREIGN KEY ([CategoryId], [SysK])
                                REFERENCES [dbo].[AssetCategories] ([Id], [SysK]);
                            END
                            
                            -- علاقة جدول الأصول بالفروع
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Assets_tbl_branches')
                            BEGIN
                                ALTER TABLE [dbo].[Assets] WITH CHECK 
                                ADD CONSTRAINT [FK_Assets_tbl_branches] FOREIGN KEY ([BranchId], [SysK])
                                REFERENCES [dbo].[tbl_branches] ([Id], [SysK]);
                            END
                            
                            -- علاقة حركات الإهلاك بجدول الأصول
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_AssetDepreciationEntries_Assets')
                            BEGIN
                                ALTER TABLE [dbo].[AssetDepreciationEntries] WITH CHECK 
                                ADD CONSTRAINT [FK_AssetDepreciationEntries_Assets] FOREIGN KEY ([AssetId], [SysK])
                                REFERENCES [dbo].[Assets] ([Id], [SysK]);
                            END
                            
                            -- علاقة حركات الاستبعاد والتخريد بجدول الأصول
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_AssetDisposals_Assets')
                            BEGIN
                                ALTER TABLE [dbo].[AssetDisposals] WITH CHECK 
                                ADD CONSTRAINT [FK_AssetDisposals_Assets] FOREIGN KEY ([AssetId], [SysK])
                                REFERENCES [dbo].[Assets] ([Id], [SysK]);
                            END";
                            
                                        ExcuteNonQuery(Con, commandText);
                            
                                        commandText = @"
                            -- =============================================
                            -- 1. جدول الشركاء الأساسي (Partners)
                            -- =============================================
                            IF NOT EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[Partners]'))
                            BEGIN
                                CREATE TABLE [dbo].[Partners] (
                                    [Id] NVARCHAR(50) NOT NULL,
                                    [SysK] NVARCHAR(50) NOT NULL,
                                    [PartnerCode] NVARCHAR(50) NULL,
                                    [PartnerName] NVARCHAR(150) NOT NULL,
                                    [Phone] NVARCHAR(50) NULL,
                                    [Address] NVARCHAR(MAX) NULL,
                                    [SharePercentage] DECIMAL(5, 2) NOT NULL DEFAULT 0, -- نسبة المساهمة / توزيع الأرباح %
                                    [OpenBalance] DECIMAL(18, 4) NOT NULL DEFAULT 0,   -- رصيد رأس المال الافتتاحي
                                    [Notes] NVARCHAR(MAX) NULL,
                                    [IsDeleted] BIT NOT NULL DEFAULT 0,
                                    [InsertDate] DATETIME NULL,
                                    [LastModifiedDate] DATETIME NULL,
                                    [CreatedDate] DATETIME NULL,
                                    [LastActionUserId] NVARCHAR(50) NULL,
                                    [CreatedUserId] NVARCHAR(50) NULL,
                                    [SyssLd] DATETIME NULL,
                                    CONSTRAINT [PK_Partners] PRIMARY KEY CLUSTERED ([Id], [SysK])
                                );
                            END
                            
                            -- =============================================
                            -- 2. جدول حركات حسابات الشركاء (رأس مال، مسحوبات، أرباح، إيداع)
                            -- =============================================
                            IF NOT EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[PartnerTransactions]'))
                            BEGIN
                                CREATE TABLE [dbo].[PartnerTransactions] (
                                    [Id] NVARCHAR(50) NOT NULL,
                                    [SysK] NVARCHAR(50) NOT NULL,
                                    [PartnerId] NVARCHAR(50) NOT NULL,
                                    [No] INT NOT NULL,
                                    [TrxDate] DATETIME NOT NULL,
                                    [TrxType] INT NOT NULL, -- 1: إيداع رأس مال، 2: مسحوبات شخصية، 3: توزيع أرباح، 4: تسوية
                                    [Amount] DECIMAL(18, 4) NOT NULL DEFAULT 0,
                                    [Notes] NVARCHAR(MAX) NULL,
                                    [IsDeleted] BIT NOT NULL DEFAULT 0,
                                    [InsertDate] DATETIME NULL,
                                    [LastModifiedDate] DATETIME NULL,
                                    [CreatedDate] DATETIME NULL,
                                    [LastActionUserId] NVARCHAR(50) NULL,
                                    [CreatedUserId] NVARCHAR(50) NULL,
                                    [SyssLd] DATETIME NULL,
                                    CONSTRAINT [PK_PartnerTransactions] PRIMARY KEY CLUSTERED ([Id], [SysK])
                                );
                            END
                            
                            -- =============================================
                            -- 3. تحديث جدول الخزينة لربطه بحركات الشركاء
                            -- =============================================
                            IF EXISTS (SELECT * FROM sys.tables WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]'))
                            BEGIN
                                IF NOT EXISTS (
                                    SELECT * FROM sys.columns 
                                    WHERE object_id = OBJECT_ID(N'[dbo].[tbl_MoneySafeTrxs]') AND name = 'PartnerId'
                                )
                                BEGIN
                                    ALTER TABLE [dbo].[tbl_MoneySafeTrxs] ADD [PartnerId] NVARCHAR(50) NULL;
                                END
                            END
                            
                            -- =============================================
                            -- 4. العلاقات (Foreign Keys)
                            -- =============================================
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_PartnerTransactions_Partners')
                            BEGIN
                                ALTER TABLE [dbo].[PartnerTransactions] WITH CHECK 
                                ADD CONSTRAINT [FK_PartnerTransactions_Partners] FOREIGN KEY ([PartnerId], [SysK])
                                REFERENCES [dbo].[Partners] ([Id], [SysK]);
                            END";

            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_SaleBill_Versions]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_SaleBill_Versions](
                            	[VersionId] [bigint] IDENTITY(1,1) NOT NULL,
                            	[BillId] [nvarchar](50) NOT NULL,
                            	[VersionNo] [int] NOT NULL,
                            	[ActionType] [nvarchar](20) NOT NULL,
                            	[CreatedAt] [datetime2](7) NOT NULL,
                            	[VersionUserId] [nvarchar](50) NULL,
                            	[VersionMachineId] [nvarchar](50) NULL,
                            	[SysK] [nvarchar](50) NOT NULL,
			                	[Date] [datetime] NOT NULL,
			                	[Count] [int] NOT NULL,
			                	[Client_Id] [nvarchar](50) NULL,
			                	[Client_Name] [nvarchar](50) NULL,
			                	[Client_Address] [nvarchar](max) NULL,
			                	[Client_Phone] [nvarchar](50) NULL,
			                	[Session_Id] [nvarchar](50) NOT NULL,
			                	[User_Id] [nvarchar](50) NULL,
			                	[Is_Cash] [bit] NULL,
			                	[is_refund] [bit] NULL,
			                	[type] [nvarchar](50) NULL,
			                	[SalaCaptinId] [nvarchar](50) NULL,
			                	[IsDone] [bit] NULL,
			                	[DeliveryManId] [nvarchar](50) NULL,
			                	[IsDeleted] [bit] NULL,
			                	[BranchId] [int] NULL,
			                	[DailyCount] [int] NULL,
			                	[YearCount] [int] NULL,
			                	[TableId] [nvarchar](50) NULL,
			                	[Total] [decimal](18, 2) NULL,
			                	[DiscountPercent] [decimal](33, 20) NULL,
			                	[DiscountValue] [decimal](18, 2) NULL,
			                	[TotalAfterDiscount] [decimal](18, 2) NULL,
			                	[Service] [decimal](18, 2) NULL,
			                	[TotalAfterService] [decimal](18, 2) NULL,
			                	[VatPercent] [decimal](18, 2) NULL,
			                	[VatValue] [decimal](18, 2) NULL,
			                	[TotalAfterVat] [decimal](18, 2) NULL,
			                	[ChargingCost] [decimal](18, 2) NULL,
			                	[FinalValue] [decimal](18, 2) NULL,
			                	[Paid] [decimal](18, 2) NULL,
			                	[Rest] [decimal](18, 2) NULL,
			                	[Printed] [bit] NULL,
			                	[KitchenPrinted] [bit] NULL,
			                	[CountPerSession] [int] NULL,
			                	[CashPaid] [decimal](18, 3) NULL,
			                	[CollectedFromDeliver] [bit] NULL,
			                	[KitchenDone] [bit] NULL,
			                	[VisaPaid] [decimal](18, 3) NULL,
			                	[PersonsCount] [int] NULL,
			                	[TableTime] [nvarchar](50) NULL,
			                	[RoomId] [nvarchar](50) NULL,
			                	[DeviceId] [nvarchar](50) NULL,
			                	[EMenuBillId] [int] NULL,
			                	[paymentTypeId] [int] NULL,
			                	[RestPaid] [decimal](18, 3) NULL,
			                	[DeliveryAreaCostId] [nvarchar](50) NULL,
			                	[Notes] [nvarchar](max) NULL,
			                	[InKitchen] [bit] NULL,
			                	[CarType] [nvarchar](100) NULL,
			                	[CarColor] [nvarchar](100) NULL,
			                	[CarPlateNo] [nvarchar](100) NULL,
			                	[CreatedDate] [datetime] NULL,
			                	[LastModifiedDate] [datetime] NULL,
			                	[LastActionUserId] [nvarchar](50) NULL,
			                	[CreatedUserId] [nvarchar](50) NULL,
			                	[SyssLd] [datetime] NULL,
			                	[IsPermanentlyDeleted] [bit] NULL,
			                	[KidsAreaEndDate] [datetime] NULL,
			                	[EntertainmentTaxValue] [decimal](18, 2) NULL,
			                	[IsManyMoneySafes] [bit] NULL,
			                	[IsVisa] [bit] NULL,
			                	[IsCashVisa] [bit] NULL,
			                	[Bill_Paid] [decimal](18, 4) NULL,
			                	[Bill_Rest] [decimal](18, 4) NULL,
                            PRIMARY KEY CLUSTERED 
                            (
                            	[VersionId] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_SaleBill_Transactions_Versions]') AND type in (N'U'))
                            BEGIN
                            CREATE TABLE [dbo].[tbl_SaleBill_Transactions_Versions](
                            	[VersionLineId] [bigint] IDENTITY(1,1) NOT NULL,
                            	[VersionId] [bigint] NOT NULL,
                            	[BillId] [nvarchar](50) NOT NULL,
                            	[TransactionId] [nvarchar](50) NOT NULL,
                            	[Id] [nvarchar](50) NOT NULL,
			                	[SysK] [nvarchar](50) NOT NULL,
			                	[sale_bill_Id] [nvarchar](50) NOT NULL,
			                	[Product_Id] [nvarchar](50) NULL,
			                	[Name] [nvarchar](max) NULL,
			                	[No] [int] NULL,
			                	[ComponentId] [nvarchar](50) NULL,
			                	[UnitPrice] [decimal](18, 2) NULL,
			                	[TotalBeforeDiscont] [decimal](18, 2) NULL,
			                	[DiscountPercent] [decimal](33, 20) NULL,
			                	[DiscountValue] [decimal](18, 2) NULL,
			                	[TotalPrice] [decimal](18, 2) NULL,
			                	[Quantity] [decimal](33, 20) NULL,
			                	[UnitId] [nvarchar](50) NULL,
			                	[Notes] [nvarchar](max) NULL,
			                	[KitchenPrinded] [bit] NULL,
			                	[QuantityPrinted] [decimal](18, 2) NULL,
			                	[QuantityToPrint] [decimal](18, 2) NULL,
			                	[RelatedTransactionId] [nvarchar](50) NULL,
			                	[UnitCost] [decimal](18, 2) NULL,
			                	[TotalCost] [decimal](18, 2) NULL,
			                	[IsDeleted] [bit] NULL,
			                	[EMenuTransactionId] [int] NULL,
			                	[IsTimeStop] [bit] NULL,
			                	[AddedDate] [datetime] NULL,
			                	[CreatedDate] [datetime] NULL,
			                	[LastModifiedDate] [datetime] NULL,
			                	[LastActionUserId] [nvarchar](50) NULL,
			                	[CreatedUserId] [nvarchar](50) NULL,
			                	[SyssLd] [datetime] NULL,
			                	[TimeStartCurrentSession] [datetime] NULL,
			                	[TotalMinutes] [decimal](18, 2) NULL,
			                	[IsPermanentlyDeleted] [bit] NULL,
                            PRIMARY KEY CLUSTERED 
                            (
                            	[VersionLineId] ASC
                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                            ) ON [PRIMARY]
                            END
                            
                            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[dbo].[DF_tbl_SaleBill_Versions_CreatedAt]') AND type = 'D')
                            BEGIN
                            ALTER TABLE [dbo].[tbl_SaleBill_Versions] ADD  CONSTRAINT [DF_tbl_SaleBill_Versions_CreatedAt]  DEFAULT (sysdatetime()) FOR [CreatedAt]
                            END
                            
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBill_Transactions_Versions_tbl_SaleBill_Versions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBill_Transactions_Versions]'))
                            ALTER TABLE [dbo].[tbl_SaleBill_Transactions_Versions]  WITH CHECK ADD  CONSTRAINT [FK_tbl_SaleBill_Transactions_Versions_tbl_SaleBill_Versions] FOREIGN KEY([VersionId])
                            REFERENCES [dbo].[tbl_SaleBill_Versions] ([VersionId])
                            
                            IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_SaleBill_Transactions_Versions_tbl_SaleBill_Versions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_SaleBill_Transactions_Versions]'))
                            ALTER TABLE [dbo].[tbl_SaleBill_Transactions_Versions] CHECK CONSTRAINT [FK_tbl_SaleBill_Transactions_Versions_tbl_SaleBill_Versions]
                            
                            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_tbl_SaleBill_Versions_BillId_VersionNo' AND object_id = OBJECT_ID(N'dbo.tbl_SaleBill_Versions'))
                            BEGIN
                                CREATE INDEX IX_tbl_SaleBill_Versions_BillId_VersionNo
                                ON dbo.tbl_SaleBill_Versions (BillId, VersionNo);
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_tbl_SaleBill_Transactions_Versions_VersionId' AND object_id = OBJECT_ID(N'dbo.tbl_SaleBill_Transactions_Versions'))
                            BEGIN
                                CREATE INDEX IX_tbl_SaleBill_Transactions_Versions_VersionId
                                ON dbo.tbl_SaleBill_Transactions_Versions (VersionId);
                            END
                            
                            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_tbl_SaleBill_Transactions_Versions_BillId' AND object_id = OBJECT_ID(N'dbo.tbl_SaleBill_Transactions_Versions'))
                            BEGIN
                                CREATE INDEX IX_tbl_SaleBill_Transactions_Versions_BillId
                                ON dbo.tbl_SaleBill_Transactions_Versions (BillId);
                            END
                            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_PurchaseBills_Versions]') AND type in (N'U'))
                            BEGIN
                                CREATE TABLE [dbo].[tbl_PurchaseBills_Versions](
                                    [VersionId] [bigint] IDENTITY(1,1) NOT NULL,
                                    [BillId] [nvarchar](50) NOT NULL,
                                    [VersionNo] [int] NOT NULL,
                                    [ActionType] [nvarchar](20) NOT NULL,
                                    [CreatedAt] [datetime2](7) NOT NULL,
                                    [VersionUserId] [nvarchar](50) NULL,
                                    [VersionMachineId] [nvarchar](50) NULL,
                                    [SysK] [nvarchar](50) NOT NULL,
                                    [Date] [datetime] NOT NULL,
                                    [Session_Id] [nvarchar](50) NULL,
                                    [casher_Id] [nvarchar](50) NULL,
                                    [Client_Id] [nvarchar](50) NULL,
                                    [Is_Refund] [bit] NULL,
                                    [No] [int] NULL,
                                    [Branch_Id] [int] NULL,
                                    [Store_Id] [nvarchar](50) NULL,
                                    [Total] [decimal](18, 2) NULL,
                                    [DiscountPercent] [decimal](18, 2) NULL,
                                    [DiscountValue] [decimal](18, 2) NULL,
                                    [TotalAfterDiscount] [decimal](18, 2) NULL,
                                    [VatPercent] [decimal](18, 2) NULL,
                                    [VatValue] [decimal](18, 2) NULL,
                                    [TotalAfterVat] [decimal](18, 2) NULL,
                                    [ChargingCost] [decimal](18, 2) NULL,
                                    [FinalValue] [decimal](18, 2) NULL,
                                    [Paid] [decimal](18, 2) NULL,
                                    [Rest] [decimal](18, 2) NULL,
                                    [ExternalBillNo] [nvarchar](50) NULL,
                                    [IsDeleted] [bit] NULL,
                                    [CreatedDate] [datetime] NULL,
                                    [LastModifiedDate] [datetime] NULL,
                                    [LastActionUserId] [nvarchar](50) NULL,
                                    [CreatedUserId] [nvarchar](50) NULL,
                                    [SyssLd] [datetime] NULL,
                                    [paymentTypeId] [nvarchar](50) NULL,
                                    [Notes] [nvarchar](4000) NULL,
                                    PRIMARY KEY CLUSTERED 
                                    (
                                        [VersionId] ASC
                                    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY];
                            END;
                            
                            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tbl_PurchaseBill_Transactions_Versions]') AND type in (N'U'))
                            BEGIN
                                CREATE TABLE [dbo].[tbl_PurchaseBill_Transactions_Versions](
                                    [VersionLineId] [bigint] IDENTITY(1,1) NOT NULL,
                                    [VersionId] [bigint] NOT NULL,
                                    [BillId] [nvarchar](50) NOT NULL,
                                    [TransactionId] [nvarchar](50) NOT NULL,
                                    [Id] [nvarchar](50) NOT NULL,
                                    [SysK] [nvarchar](50) NOT NULL,
                                    [Component_Id] [nvarchar](50) NULL,
                                    [Bill_Id] [nvarchar](50) NOT NULL,
                                    [Quantity] [decimal](18, 4) NULL,
                                    [No] [int] NULL,
                                    [UnitPrice] [decimal](18, 4) NULL,
                                    [TotalBeforeDiscont] [decimal](18, 4) NULL,
                                    [DiscountPercent] [decimal](18, 4) NULL,
                                    [DiscountValue] [decimal](18, 4) NULL,
                                    [TotalPrice] [decimal](18, 4) NULL,
                                    [ItemId] [nvarchar](50) NULL,
                                    [ExternalBillNo] [nvarchar](50) NULL,
                                    [UnitId] [nvarchar](50) NULL,
                                    [CreatedDate] [datetime] NULL,
                                    [LastModifiedDate] [datetime] NULL,
                                    [LastActionUserId] [nvarchar](50) NULL,
                                    [CreatedUserId] [nvarchar](50) NULL,
                                    [SyssLd] [datetime] NULL,
                                    [IsDeleted] [bit] NULL,
                                    [VatPercent] [decimal](18, 4) NULL,
                                    [VatValue] [decimal](18, 4) NULL,
                                    [TotalAfterVat] [decimal](18, 4) NULL,
                                    PRIMARY KEY CLUSTERED 
                                    (
                                        [VersionLineId] ASC
                                    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                ) ON [PRIMARY];
                            END;
                            
                            IF NOT EXISTS (SELECT * FROM sys.default_constraints WHERE name = N'DF_tbl_PurchaseBills_Versions_CreatedAt' AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_PurchaseBills_Versions]'))
                            BEGIN
                                ALTER TABLE [dbo].[tbl_PurchaseBills_Versions] 
                                ADD CONSTRAINT [DF_tbl_PurchaseBills_Versions_CreatedAt] DEFAULT (sysdatetime()) FOR [CreatedAt];
                            END;
                            
                            IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_tbl_PurchaseBill_Transactions_Versions_tbl_PurchaseBills_Versions]') AND parent_object_id = OBJECT_ID(N'[dbo].[tbl_PurchaseBill_Transactions_Versions]'))
                            BEGIN
                                ALTER TABLE [dbo].[tbl_PurchaseBill_Transactions_Versions] WITH CHECK 
                                ADD CONSTRAINT [FK_tbl_PurchaseBill_Transactions_Versions_tbl_PurchaseBills_Versions] FOREIGN KEY([VersionId])
                                REFERENCES [dbo].[tbl_PurchaseBills_Versions] ([VersionId]);
                            
                                ALTER TABLE [dbo].[tbl_PurchaseBill_Transactions_Versions] CHECK CONSTRAINT [FK_tbl_PurchaseBill_Transactions_Versions_tbl_PurchaseBills_Versions];
                            END;
                            
                            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_tbl_PurchaseBills_Versions_BillId_VersionNo' AND object_id = OBJECT_ID(N'dbo.tbl_PurchaseBills_Versions'))
                            BEGIN
                                CREATE INDEX IX_tbl_PurchaseBills_Versions_BillId_VersionNo
                                ON dbo.tbl_PurchaseBills_Versions (BillId, VersionNo);
                            END;
                            
                            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_tbl_PurchaseBill_Transactions_Versions_VersionId' AND object_id = OBJECT_ID(N'dbo.tbl_PurchaseBill_Transactions_Versions'))
                            BEGIN
                                CREATE INDEX IX_tbl_PurchaseBill_Transactions_Versions_VersionId
                                ON dbo.tbl_PurchaseBill_Transactions_Versions (VersionId);
                            END;
                            
                            IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_tbl_PurchaseBill_Transactions_Versions_BillId' AND object_id = OBJECT_ID(N'dbo.tbl_PurchaseBill_Transactions_Versions'))
                            BEGIN
                                CREATE INDEX IX_tbl_PurchaseBill_Transactions_Versions_BillId
                                ON dbo.tbl_PurchaseBill_Transactions_Versions (BillId);
                            END;
                            ";
            ExcuteNonQuery(Con, commandText);

            commandText = @"IF NOT EXISTS (
                    SELECT * 
                    FROM   sys.columns 
                    WHERE  object_id = OBJECT_ID(N'[dbo].[tbl_branches]') 
                           AND name = 'ProfitCostMethod'
                )
                BEGIN
                    ALTER TABLE tbl_branches
                    ADD ProfitCostMethod INT NOT NULL DEFAULT 1;
                END";

            ExcuteNonQuery(Con, commandText);


            string createStubSql = @"
IF OBJECT_ID(N'[dbo].[sp_CalculateProfitByMethod]', N'P') IS NULL
    EXEC(N'CREATE PROCEDURE [dbo].[sp_CalculateProfitByMethod] 
        @SysK NVARCHAR(50), 
        @FromDate DATETIME, 
        @ToDate DATETIME, 
        @BranchId INT = NULL, 
        @DefaultBranchId INT = 1, 
        @ReportType INT = 1, 
        @SearchText NVARCHAR(100) = NULL 
    AS BEGIN SET NOCOUNT ON; END');";
            ExcuteNonQuery(Con, createStubSql);

            string alterProcBody = @"
ALTER PROCEDURE [dbo].[sp_CalculateProfitByMethod]
    @SysK NVARCHAR(50),
    @FromDate DATETIME,
    @ToDate DATETIME,
    @BranchId INT = NULL,
    @DefaultBranchId INT = 1,
    @ReportType INT = 1, -- 1: تفصيلي بالأصناف | 2: إجمالي يومي
    @SearchText NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- تنظيف احترازي للجداول المؤقتة إن وجدت مسبقاً في نفس الـ Session
    IF OBJECT_ID('tempdb..#UnifiedPurchases') IS NOT NULL DROP TABLE #UnifiedPurchases;
    IF OBJECT_ID('tempdb..#WeightedAvgCalc') IS NOT NULL DROP TABLE #WeightedAvgCalc;
    IF OBJECT_ID('tempdb..#ExplodedSales') IS NOT NULL DROP TABLE #ExplodedSales;

    -- جلب سياسة تقييم المخزون من إعدادات الفرع (1: المتوسط المرجح | 2: FIFO | 3: LIFO)
    DECLARE @CostMethod INT = 1;
    SELECT @CostMethod = ISNULL(ProfitCostMethod, 1)
    FROM tbl_branches
    WHERE Id = ISNULL(@BranchId, @DefaultBranchId)
      AND SysK = @SysK;

    SET @FromDate = CAST(CAST(@FromDate AS DATE) AS DATETIME);
    SET @ToDate = DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(CAST(@ToDate AS DATE) AS DATETIME)));

    -- 1. تجميع فواتير الشراء على مستوى الشركة بالكامل (المخزن الرئيسي وكل الفروع)
    ;WITH NormalizedPurchases AS (
        SELECT 
            COALESCE(NULLIF(t.Component_Id, ''), t.ItemId) AS StockId,
            b.Date AS PurchaseDate,
            ISNULL(t.Quantity, 0) * (
                ISNULL(uTrx.QuantityFromParent, 1) / NULLIF(ISNULL(uBase.QuantityFromParent, 1), 0)
            ) AS BaseQty,
            ISNULL(t.TotalPrice, 0) AS TotalPurchaseCost
        FROM tbl_Purchase_Bill_Transactions t
        INNER JOIN tbl_purchase_bills b ON t.Bill_Id = b.Id
        LEFT JOIN tbl_units uTrx ON t.UnitId = uTrx.Id AND uTrx.SysK = @SysK
        LEFT JOIN tbl_product pr ON t.ItemId = pr.Id AND pr.SysK = @SysK
        LEFT JOIN tbl_component cm ON t.Component_Id = cm.Id AND cm.SysK = @SysK
        LEFT JOIN tbl_units uBase ON COALESCE(cm.UnitId, pr.UnitId) = uBase.Id AND uBase.SysK = @SysK
        WHERE b.SysK = @SysK
          AND t.SysK = @SysK
          AND ISNULL(b.IsDeleted, 0) = 0 
          AND ISNULL(t.IsDeleted, 0) = 0
          AND ISNULL(b.Is_Refund, 0) = 0
          AND b.Date <= @ToDate
    )
    SELECT 
        StockId,
        PurchaseDate,
        BaseQty AS Qty,
        TotalPurchaseCost,
        CASE WHEN BaseQty > 0 THEN (TotalPurchaseCost / BaseQty) ELSE 0 END AS BaseUnitCost,
        SUM(BaseQty) OVER (
            PARTITION BY StockId 
            ORDER BY PurchaseDate ASC 
            ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
        ) AS FifoPrevQty,
        SUM(BaseQty) OVER (
            PARTITION BY StockId 
            ORDER BY PurchaseDate ASC
        ) AS FifoCurrQty,
        SUM(BaseQty) OVER (
            PARTITION BY StockId 
            ORDER BY PurchaseDate DESC 
            ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
        ) AS LifoPrevQty,
        SUM(BaseQty) OVER (
            PARTITION BY StockId 
            ORDER BY PurchaseDate DESC
        ) AS LifoCurrQty
    INTO #UnifiedPurchases
    FROM NormalizedPurchases
    WHERE BaseQty > 0;

    CREATE INDEX IX_UnifiedPurchases_StockId ON #UnifiedPurchases(StockId);

    SELECT 
        StockId,
        CASE WHEN SUM(Qty) > 0 THEN SUM(TotalPurchaseCost) / SUM(Qty) ELSE 0 END AS AvgBaseCost
    INTO #WeightedAvgCalc
    FROM #UnifiedPurchases
    GROUP BY StockId;

    -- 2. تفكيك سطور المبيعات على مستوى الشركة (مع الاحتفاظ بـ BranchId لفلترة العرض فقط)
    SELECT 
        b.Id AS SaleBillId,
        t.Id AS SaleTransId,
        b.BranchId AS SaleBranchId,
        CAST(b.Date AS DATE) AS SaleDay,
        b.Date AS ExactDate,
        COALESCE(NULLIF(t.Product_Id, ''), t.ComponentId) AS DisplayProductId,
        t.Name AS TransItemName,
        CASE 
            WHEN prod.StockTypeIndex = 1 AND pc.Component_Id IS NOT NULL THEN pc.Component_Id
            ELSE COALESCE(NULLIF(t.ComponentId, ''), t.Product_Id)
        END AS StockId,
        CASE WHEN ISNULL(b.is_refund, 0) = 0 THEN ISNULL(t.Quantity, 0) ELSE -ISNULL(t.Quantity, 0) END AS SoldProductQty,
        CASE WHEN ISNULL(b.is_refund, 0) = 0 THEN ISNULL(t.TotalPrice, 0) ELSE -ISNULL(t.TotalPrice, 0) END AS SoldProductAmount,
        (CASE WHEN ISNULL(b.is_refund, 0) = 0 THEN ISNULL(t.Quantity, 0) ELSE -ISNULL(t.Quantity, 0) END)
        * (ISNULL(uTrx.QuantityFromParent, 1) / NULLIF(ISNULL(uProdBase.QuantityFromParent, 1), 0))
        * CASE 
            WHEN prod.StockTypeIndex = 1 AND pc.Id IS NOT NULL THEN 
                ISNULL(pc.Quantity, 1) * (ISNULL(uCompTrx.QuantityFromParent, 1) / NULLIF(ISNULL(uCompBase.QuantityFromParent, 1), 0))
            ELSE 1 
          END AS StockConsumedBaseQty,
        COALESCE(NULLIF(t.UnitCost, 0), comp.PurchasePrice, prod.PurchasePrice, 0) AS FallbackUnitCost
    INTO #ExplodedSales
    FROM tbl_sale_bill_transactions t
    INNER JOIN tbl_SaleBills b ON t.sale_bill_Id = b.Id
    LEFT JOIN tbl_product prod ON t.Product_Id = prod.Id AND prod.SysK = @SysK
    LEFT JOIN tbl_units uTrx ON t.UnitId = uTrx.Id AND uTrx.SysK = @SysK
    LEFT JOIN tbl_units uProdBase ON prod.UnitId = uProdBase.Id AND uProdBase.SysK = @SysK
    LEFT JOIN tbl_product_components pc 
        ON prod.StockTypeIndex = 1
        AND t.Product_Id = pc.Product_Id 
        AND (t.ComponentId IS NULL OR t.ComponentId = '')
        AND pc.SysK = @SysK 
        AND ISNULL(pc.IsDeleted, 0) = 0
    LEFT JOIN tbl_component comp ON COALESCE(NULLIF(t.ComponentId, ''), pc.Component_Id) = comp.Id AND comp.SysK = @SysK
    LEFT JOIN tbl_units uCompTrx ON pc.UnitId = uCompTrx.Id AND uCompTrx.SysK = @SysK
    LEFT JOIN tbl_units uCompBase ON comp.UnitId = uCompBase.Id AND uCompBase.SysK = @SysK
    WHERE b.SysK = @SysK
      AND t.SysK = @SysK
      AND ISNULL(b.IsDeleted, 0) = 0 
      AND ISNULL(t.IsDeleted, 0) = 0
      AND b.Date <= @ToDate;

    -- =========================================================
    -- التقرير 1: تفصيلي بالأصناف
    -- =========================================================
    IF @ReportType = 1
    BEGIN
        ;WITH DistinctTrans AS (
            SELECT DISTINCT
                SaleTransId,
                DisplayProductId,
                TransItemName,
                SoldProductQty,
                SoldProductAmount
            FROM #ExplodedSales
            WHERE ExactDate >= @FromDate
              AND (@BranchId IS NULL OR SaleBranchId = @BranchId)
        ),
        ProductSalesSummary AS (
            SELECT 
                DisplayProductId,
                MAX(TransItemName) AS FallbackName,
                SUM(SoldProductQty) AS PeriodSoldQty,
                SUM(SoldProductAmount) AS PeriodSalesAmount
            FROM DistinctTrans
            GROUP BY DisplayProductId
        ),
        StockUsagePeriod AS (
            SELECT 
                DisplayProductId,
                StockId,
                MAX(FallbackUnitCost) AS FallbackUnitCost,
                SUM(CASE WHEN ExactDate < @FromDate THEN StockConsumedBaseQty ELSE 0 END) AS GlobalConsumedBefore,
                SUM(StockConsumedBaseQty) AS GlobalConsumedUpToEnd,
                SUM(CASE WHEN ExactDate >= @FromDate AND (@BranchId IS NULL OR SaleBranchId = @BranchId) THEN StockConsumedBaseQty ELSE 0 END) AS BranchPeriodConsumedQty,
                SUM(CASE WHEN ExactDate >= @FromDate THEN StockConsumedBaseQty ELSE 0 END) AS GlobalPeriodConsumedQty
            FROM #ExplodedSales
            GROUP BY DisplayProductId, StockId
        ),
        StockLineCosts AS (
            SELECT 
                u.DisplayProductId,
                CASE 
                    WHEN @CostMethod = 1 THEN 
                        u.BranchPeriodConsumedQty * COALESCE(NULLIF(w.AvgBaseCost, 0), u.FallbackUnitCost)
                    WHEN @CostMethod = 2 THEN 
                        COALESCE(NULLIF(fifo.CostVal, 0), u.GlobalPeriodConsumedQty * u.FallbackUnitCost) 
                        * (u.BranchPeriodConsumedQty / NULLIF(u.GlobalPeriodConsumedQty, 0))
                    WHEN @CostMethod = 3 THEN 
                        COALESCE(NULLIF(lifo.CostVal, 0), u.GlobalPeriodConsumedQty * u.FallbackUnitCost)
                        * (u.BranchPeriodConsumedQty / NULLIF(u.GlobalPeriodConsumedQty, 0))
                END AS LineCost
            FROM StockUsagePeriod u
            LEFT JOIN #WeightedAvgCalc w ON u.StockId = w.StockId
            OUTER APPLY (
                SELECT SUM(SliceCost) AS CostVal
                FROM (
                    SELECT 
                        (CASE WHEN u.GlobalConsumedUpToEnd < p.FifoCurrQty THEN u.GlobalConsumedUpToEnd ELSE p.FifoCurrQty END - 
                         CASE WHEN u.GlobalConsumedBefore > ISNULL(p.FifoPrevQty, 0) THEN u.GlobalConsumedBefore ELSE ISNULL(p.FifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
                    FROM #UnifiedPurchases p
                    WHERE p.StockId = u.StockId 
                      AND p.FifoCurrQty > u.GlobalConsumedBefore 
                      AND ISNULL(p.FifoPrevQty, 0) < u.GlobalConsumedUpToEnd
                ) sFifo
            ) fifo
            OUTER APPLY (
                SELECT SUM(SliceCost) AS CostVal
                FROM (
                    SELECT 
                        (CASE WHEN u.GlobalConsumedUpToEnd < p.LifoCurrQty THEN u.GlobalConsumedUpToEnd ELSE p.LifoCurrQty END - 
                         CASE WHEN u.GlobalConsumedBefore > ISNULL(p.LifoPrevQty, 0) THEN u.GlobalConsumedBefore ELSE ISNULL(p.LifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
                    FROM #UnifiedPurchases p
                    WHERE p.StockId = u.StockId 
                      AND p.LifoCurrQty > u.GlobalConsumedBefore 
                      AND ISNULL(p.LifoPrevQty, 0) < u.GlobalConsumedUpToEnd
                ) sLifo
            ) lifo
            WHERE u.BranchPeriodConsumedQty <> 0
        ),
        ProductCostSummary AS (
            SELECT 
                DisplayProductId,
                SUM(LineCost) AS TotalProductCost
            FROM StockLineCosts
            GROUP BY DisplayProductId
        )
        SELECT 
            s.DisplayProductId AS ItemId,
            COALESCE(NULLIF(pr.Barcode, ''), NULLIF(cm.Barcode, ''), '-') AS Barcode,
            COALESCE(pr.Name, cm.Name, s.FallbackName, N'صنف غير معرف') AS ItemName,
            CAST(s.PeriodSoldQty AS DECIMAL(18, 2)) AS SoldQty,
            CAST(CASE WHEN s.PeriodSoldQty <> 0 THEN (s.PeriodSalesAmount / s.PeriodSoldQty) ELSE 0 END AS DECIMAL(18, 2)) AS AvgSellPrice,
            CAST(s.PeriodSalesAmount AS DECIMAL(18, 2)) AS TotalSales,
            CAST(CASE WHEN s.PeriodSoldQty <> 0 THEN (ISNULL(c.TotalProductCost, 0) / s.PeriodSoldQty) ELSE 0 END AS DECIMAL(18, 2)) AS AvgCostPrice,
            CAST(ISNULL(c.TotalProductCost, 0) AS DECIMAL(18, 2)) AS TotalCost,
            CAST(s.PeriodSalesAmount - ISNULL(c.TotalProductCost, 0) AS DECIMAL(18, 2)) AS NetProfit,
            CAST(CASE WHEN s.PeriodSalesAmount > 0 THEN ((s.PeriodSalesAmount - ISNULL(c.TotalProductCost, 0)) / s.PeriodSalesAmount) * 100 ELSE 0 END AS DECIMAL(18, 2)) AS ProfitMarginPercent,
            @CostMethod AS AppliedMethod
        FROM ProductSalesSummary s
        LEFT JOIN ProductCostSummary c ON s.DisplayProductId = c.DisplayProductId
        LEFT JOIN tbl_product pr ON s.DisplayProductId = pr.Id AND pr.SysK = @SysK
        LEFT JOIN tbl_component cm ON s.DisplayProductId = cm.Id AND cm.SysK = @SysK
        WHERE s.PeriodSoldQty <> 0
          AND (@SearchText IS NULL OR @SearchText = '' 
                OR pr.Name LIKE N'%' + @SearchText + '%' 
                OR cm.Name LIKE N'%' + @SearchText + '%'
                OR s.FallbackName LIKE N'%' + @SearchText + '%'
                OR pr.Barcode = @SearchText
                OR cm.Barcode = @SearchText)
        ORDER BY NetProfit DESC;
    END

    -- =========================================================
    -- التقرير 2: إجمالي يومي
    -- =========================================================
    ELSE IF @ReportType = 2
    BEGIN
        ;WITH DistinctDailySales AS (
            SELECT DISTINCT
                SaleTransId,
                SaleDay,
                SoldProductAmount
            FROM #ExplodedSales
            WHERE ExactDate >= @FromDate
              AND (@BranchId IS NULL OR SaleBranchId = @BranchId)
        ),
        DailySalesTotals AS (
            SELECT 
                SaleDay,
                SUM(SoldProductAmount) AS TotalSales
            FROM DistinctDailySales
            GROUP BY SaleDay
        ),
        DailyStockUsage AS (
            SELECT 
                SaleDay,
                StockId,
                MAX(FallbackUnitCost) AS FallbackUnitCost,
                SUM(CASE WHEN (@BranchId IS NULL OR SaleBranchId = @BranchId) THEN StockConsumedBaseQty ELSE 0 END) AS BranchDayConsumedQty,
                SUM(StockConsumedBaseQty) AS GlobalDayConsumedQty
            FROM #ExplodedSales
            WHERE ExactDate >= @FromDate
            GROUP BY SaleDay, StockId
            HAVING SUM(CASE WHEN (@BranchId IS NULL OR SaleBranchId = @BranchId) THEN StockConsumedBaseQty ELSE 0 END) <> 0
        ),
        DailyStockCumulative AS (
            SELECT 
                d.SaleDay,
                d.StockId,
                d.FallbackUnitCost,
                d.BranchDayConsumedQty,
                d.GlobalDayConsumedQty,
                ISNULL((SELECT SUM(e.StockConsumedBaseQty) FROM #ExplodedSales e WHERE e.StockId = d.StockId AND e.SaleDay < d.SaleDay), 0) AS GlobalConsumedBeforeDay,
                ISNULL((SELECT SUM(e.StockConsumedBaseQty) FROM #ExplodedSales e WHERE e.StockId = d.StockId AND e.SaleDay <= d.SaleDay), 0) AS GlobalConsumedUpToDay
            FROM DailyStockUsage d
        ),
        DailyStockLineCosts AS (
            SELECT 
                dc.SaleDay,
                CASE 
                    WHEN @CostMethod = 1 THEN 
                        dc.BranchDayConsumedQty * COALESCE(NULLIF(w.AvgBaseCost, 0), dc.FallbackUnitCost)
                    WHEN @CostMethod = 2 THEN 
                        COALESCE(NULLIF(fifo.CostVal, 0), dc.GlobalDayConsumedQty * dc.FallbackUnitCost)
                        * (dc.BranchDayConsumedQty / NULLIF(dc.GlobalDayConsumedQty, 0))
                    WHEN @CostMethod = 3 THEN 
                        COALESCE(NULLIF(lifo.CostVal, 0), dc.GlobalDayConsumedQty * dc.FallbackUnitCost)
                        * (dc.BranchDayConsumedQty / NULLIF(dc.GlobalDayConsumedQty, 0))
                END AS LineCost
            FROM DailyStockCumulative dc
            LEFT JOIN #WeightedAvgCalc w ON dc.StockId = w.StockId
            OUTER APPLY (
                SELECT SUM(SliceCost) AS CostVal
                FROM (
                    SELECT 
                        (CASE WHEN dc.GlobalConsumedUpToDay < p.FifoCurrQty THEN dc.GlobalConsumedUpToDay ELSE p.FifoCurrQty END - 
                         CASE WHEN dc.GlobalConsumedBeforeDay > ISNULL(p.FifoPrevQty, 0) THEN dc.GlobalConsumedBeforeDay ELSE ISNULL(p.FifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
                    FROM #UnifiedPurchases p
                    WHERE p.StockId = dc.StockId 
                      AND p.FifoCurrQty > dc.GlobalConsumedBeforeDay 
                      AND ISNULL(p.FifoPrevQty, 0) < dc.GlobalConsumedUpToDay
                ) sFifo
            ) fifo
            OUTER APPLY (
                SELECT SUM(SliceCost) AS CostVal
                FROM (
                    SELECT 
                        (CASE WHEN dc.GlobalConsumedUpToDay < p.LifoCurrQty THEN dc.GlobalConsumedUpToDay ELSE p.LifoCurrQty END - 
                         CASE WHEN dc.GlobalConsumedBeforeDay > ISNULL(p.LifoPrevQty, 0) THEN dc.GlobalConsumedBeforeDay ELSE ISNULL(p.LifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
                    FROM #UnifiedPurchases p
                    WHERE p.StockId = dc.StockId 
                      AND p.LifoCurrQty > dc.GlobalConsumedBeforeDay 
                      AND ISNULL(p.LifoPrevQty, 0) < dc.GlobalConsumedUpToDay
                ) sLifo
            ) lifo
        ),
        DailyCostTotals AS (
            SELECT 
                SaleDay,
                SUM(LineCost) AS TotalCost
            FROM DailyStockLineCosts
            GROUP BY SaleDay
        )
        SELECT 
            CONVERT(VARCHAR(10), s.SaleDay, 111) AS DayDate,
            CAST(s.TotalSales AS DECIMAL(18, 2)) AS TotalSales,
            CAST(ISNULL(c.TotalCost, 0) AS DECIMAL(18, 2)) AS TotalCost,
            @CostMethod AS AppliedMethod
        FROM DailySalesTotals s
        LEFT JOIN DailyCostTotals c ON s.SaleDay = c.SaleDay
        ORDER BY s.SaleDay ASC;
    END

    -- تنظيف الجداول المؤقتة في النهاية
    DROP TABLE #UnifiedPurchases;
    DROP TABLE #WeightedAvgCalc;
    DROP TABLE #ExplodedSales;
END";
            commandText = $"EXEC(N'{alterProcBody.Replace("'", "''")}');";
            ExcuteNonQuery(Con, commandText);

            string escapedAlterSql = alterProcBody.Replace("'", "''");
            commandText = $"EXEC(N'{escapedAlterSql}');";
            ExcuteNonQuery(Con, commandText);

            #region MyRegion
            //            commandText = @"
            //-- التحقق مما إذا كان الـ Stored Procedure غير موجود، فنقوم بإنشائه فارغاً أولاً
            //IF OBJECT_ID(N'[dbo].[sp_CalculateProfitByMethod]', N'P') IS NULL
            //    EXEC(N'CREATE PROCEDURE [dbo].[sp_CalculateProfitByMethod] @SysK NVARCHAR(50), @FromDate DATETIME, @ToDate DATETIME, @BranchId INT = NULL, @DefaultBranchId INT = 1, @ReportType INT = 1, @SearchText NVARCHAR(100) = NULL AS BEGIN SET NOCOUNT ON; END');
            //GO

            //-- بعد التأكد من وجوده بالتأكيد، نقوم بتعديله وتعبئة محتوياته بالكامل
            //ALTER PROCEDURE [dbo].[sp_CalculateProfitByMethod]
            //    @SysK NVARCHAR(50),
            //    @FromDate DATETIME,
            //    @ToDate DATETIME,
            //    @BranchId INT = NULL,
            //    @DefaultBranchId INT = 1,
            //    @ReportType INT = 1, -- 1: تفصيلي بالأصناف | 2: إجمالي يومي
            //    @SearchText NVARCHAR(100) = NULL
            //AS
            //BEGIN
            //    SET NOCOUNT ON;

            //    -- تنظيف احترازي للجداول المؤقتة إن وجدت مسبقاً في نفس الـ Session
            //    IF OBJECT_ID('tempdb..#UnifiedPurchases') IS NOT NULL DROP TABLE #UnifiedPurchases;
            //    IF OBJECT_ID('tempdb..#WeightedAvgCalc') IS NOT NULL DROP TABLE #WeightedAvgCalc;
            //    IF OBJECT_ID('tempdb..#ExplodedSales') IS NOT NULL DROP TABLE #ExplodedSales;

            //    -- جلب سياسة تقييم المخزون من إعدادات الفرع (1: المتوسط المرجح | 2: FIFO | 3: LIFO)
            //    DECLARE @CostMethod INT = 1;
            //    SELECT @CostMethod = ISNULL(ProfitCostMethod, 1)
            //    FROM tbl_branches
            //    WHERE Id = ISNULL(@BranchId, @DefaultBranchId)
            //      AND SysK = @SysK;

            //    SET @FromDate = CAST(CAST(@FromDate AS DATE) AS DATETIME);
            //    SET @ToDate = DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(CAST(@ToDate AS DATE) AS DATETIME)));

            //    -- 1. تجميع فواتير الشراء على مستوى الشركة بالكامل (المخزن الرئيسي وكل الفروع)
            //    ;WITH NormalizedPurchases AS (
            //        SELECT 
            //            COALESCE(NULLIF(t.Component_Id, ''), t.ItemId) AS StockId,
            //            b.Date AS PurchaseDate,
            //            ISNULL(t.Quantity, 0) * (
            //                ISNULL(uTrx.QuantityFromParent, 1) / NULLIF(ISNULL(uBase.QuantityFromParent, 1), 0)
            //            ) AS BaseQty,
            //            ISNULL(t.TotalPrice, 0) AS TotalPurchaseCost
            //        FROM tbl_Purchase_Bill_Transactions t
            //        INNER JOIN tbl_purchase_bills b ON t.Bill_Id = b.Id
            //        LEFT JOIN tbl_units uTrx ON t.UnitId = uTrx.Id AND uTrx.SysK = @SysK
            //        LEFT JOIN tbl_product pr ON t.ItemId = pr.Id AND pr.SysK = @SysK
            //        LEFT JOIN tbl_component cm ON t.Component_Id = cm.Id AND cm.SysK = @SysK
            //        LEFT JOIN tbl_units uBase ON COALESCE(cm.UnitId, pr.UnitId) = uBase.Id AND uBase.SysK = @SysK
            //        WHERE b.SysK = @SysK
            //          AND t.SysK = @SysK
            //          AND ISNULL(b.IsDeleted, 0) = 0 
            //          AND ISNULL(t.IsDeleted, 0) = 0
            //          AND ISNULL(b.Is_Refund, 0) = 0
            //          AND b.Date <= @ToDate
            //    )
            //    SELECT 
            //        StockId,
            //        PurchaseDate,
            //        BaseQty AS Qty,
            //        TotalPurchaseCost,
            //        CASE WHEN BaseQty > 0 THEN (TotalPurchaseCost / BaseQty) ELSE 0 END AS BaseUnitCost,
            //        SUM(BaseQty) OVER (
            //            PARTITION BY StockId 
            //            ORDER BY PurchaseDate ASC 
            //            ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
            //        ) AS FifoPrevQty,
            //        SUM(BaseQty) OVER (
            //            PARTITION BY StockId 
            //            ORDER BY PurchaseDate ASC
            //        ) AS FifoCurrQty,
            //        SUM(BaseQty) OVER (
            //            PARTITION BY StockId 
            //            ORDER BY PurchaseDate DESC 
            //            ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
            //        ) AS LifoPrevQty,
            //        SUM(BaseQty) OVER (
            //            PARTITION BY StockId 
            //            ORDER BY PurchaseDate DESC
            //        ) AS LifoCurrQty
            //    INTO #UnifiedPurchases
            //    FROM NormalizedPurchases
            //    WHERE BaseQty > 0;

            //    CREATE INDEX IX_UnifiedPurchases_StockId ON #UnifiedPurchases(StockId);

            //    SELECT 
            //        StockId,
            //        CASE WHEN SUM(Qty) > 0 THEN SUM(TotalPurchaseCost) / SUM(Qty) ELSE 0 END AS AvgBaseCost
            //    INTO #WeightedAvgCalc
            //    FROM #UnifiedPurchases
            //    GROUP BY StockId;

            //    -- 2. تفكيك سطور المبيعات على مستوى الشركة (مع الاحتفاظ بـ BranchId لفلترة العرض فقط)
            //    SELECT 
            //        b.Id AS SaleBillId,
            //        t.Id AS SaleTransId,
            //        b.BranchId AS SaleBranchId,
            //        CAST(b.Date AS DATE) AS SaleDay,
            //        b.Date AS ExactDate,
            //        COALESCE(NULLIF(t.Product_Id, ''), t.ComponentId) AS DisplayProductId,
            //        t.Name AS TransItemName,
            //        CASE 
            //            WHEN prod.StockTypeIndex = 1 AND pc.Component_Id IS NOT NULL THEN pc.Component_Id
            //            ELSE COALESCE(NULLIF(t.ComponentId, ''), t.Product_Id)
            //        END AS StockId,
            //        CASE WHEN ISNULL(b.is_refund, 0) = 0 THEN ISNULL(t.Quantity, 0) ELSE -ISNULL(t.Quantity, 0) END AS SoldProductQty,
            //        CASE WHEN ISNULL(b.is_refund, 0) = 0 THEN ISNULL(t.TotalPrice, 0) ELSE -ISNULL(t.TotalPrice, 0) END AS SoldProductAmount,
            //        (CASE WHEN ISNULL(b.is_refund, 0) = 0 THEN ISNULL(t.Quantity, 0) ELSE -ISNULL(t.Quantity, 0) END)
            //        * (ISNULL(uTrx.QuantityFromParent, 1) / NULLIF(ISNULL(uProdBase.QuantityFromParent, 1), 0))
            //        * CASE 
            //            WHEN prod.StockTypeIndex = 1 AND pc.Id IS NOT NULL THEN 
            //                ISNULL(pc.Quantity, 1) * (ISNULL(uCompTrx.QuantityFromParent, 1) / NULLIF(ISNULL(uCompBase.QuantityFromParent, 1), 0))
            //            ELSE 1 
            //          END AS StockConsumedBaseQty,
            //        COALESCE(NULLIF(t.UnitCost, 0), comp.PurchasePrice, prod.PurchasePrice, 0) AS FallbackUnitCost
            //    INTO #ExplodedSales
            //    FROM tbl_sale_bill_transactions t
            //    INNER JOIN tbl_SaleBills b ON t.sale_bill_Id = b.Id
            //    LEFT JOIN tbl_product prod ON t.Product_Id = prod.Id AND prod.SysK = @SysK
            //    LEFT JOIN tbl_units uTrx ON t.UnitId = uTrx.Id AND uTrx.SysK = @SysK
            //    LEFT JOIN tbl_units uProdBase ON prod.UnitId = uProdBase.Id AND uProdBase.SysK = @SysK
            //    LEFT JOIN tbl_product_components pc 
            //        ON prod.StockTypeIndex = 1
            //        AND t.Product_Id = pc.Product_Id 
            //        AND (t.ComponentId IS NULL OR t.ComponentId = '')
            //        AND pc.SysK = @SysK 
            //        AND ISNULL(pc.IsDeleted, 0) = 0
            //    LEFT JOIN tbl_component comp ON COALESCE(NULLIF(t.ComponentId, ''), pc.Component_Id) = comp.Id AND comp.SysK = @SysK
            //    LEFT JOIN tbl_units uCompTrx ON pc.UnitId = uCompTrx.Id AND uCompTrx.SysK = @SysK
            //    LEFT JOIN tbl_units uCompBase ON comp.UnitId = uCompBase.Id AND uCompBase.SysK = @SysK
            //    WHERE b.SysK = @SysK
            //      AND t.SysK = @SysK
            //      AND ISNULL(b.IsDeleted, 0) = 0 
            //      AND ISNULL(t.IsDeleted, 0) = 0
            //      AND b.Date <= @ToDate;

            //    -- =========================================================
            //    -- التقرير 1: تفصيلي بالأصناف
            //    -- =========================================================

            //    IF @ReportType = 1
            //    BEGIN
            //        ;WITH DistinctTrans AS (
            //            SELECT DISTINCT
            //                SaleTransId,
            //                DisplayProductId,
            //                TransItemName,
            //                SoldProductQty,
            //                SoldProductAmount
            //            FROM #ExplodedSales
            //            WHERE ExactDate >= @FromDate
            //              AND (@BranchId IS NULL OR SaleBranchId = @BranchId)
            //        ),
            //        ProductSalesSummary AS (
            //            SELECT 
            //                DisplayProductId,
            //                MAX(TransItemName) AS FallbackName,
            //                SUM(SoldProductQty) AS PeriodSoldQty,
            //                SUM(SoldProductAmount) AS PeriodSalesAmount
            //            FROM DistinctTrans
            //            GROUP BY DisplayProductId
            //        ),
            //        StockUsagePeriod AS (
            //            SELECT 
            //                DisplayProductId,
            //                StockId,
            //                MAX(FallbackUnitCost) AS FallbackUnitCost,
            //                SUM(CASE WHEN ExactDate < @FromDate THEN StockConsumedBaseQty ELSE 0 END) AS GlobalConsumedBefore,
            //                SUM(StockConsumedBaseQty) AS GlobalConsumedUpToEnd,
            //                SUM(CASE WHEN ExactDate >= @FromDate AND (@BranchId IS NULL OR SaleBranchId = @BranchId) THEN StockConsumedBaseQty ELSE 0 END) AS BranchPeriodConsumedQty,
            //                SUM(CASE WHEN ExactDate >= @FromDate THEN StockConsumedBaseQty ELSE 0 END) AS GlobalPeriodConsumedQty
            //            FROM #ExplodedSales
            //            GROUP BY DisplayProductId, StockId
            //        ),
            //        StockLineCosts AS (
            //            SELECT 
            //                u.DisplayProductId,
            //                CASE 
            //                    WHEN @CostMethod = 1 THEN 
            //                        u.BranchPeriodConsumedQty * COALESCE(NULLIF(w.AvgBaseCost, 0), u.FallbackUnitCost)
            //                    WHEN @CostMethod = 2 THEN 
            //                        COALESCE(NULLIF(fifo.CostVal, 0), u.GlobalPeriodConsumedQty * u.FallbackUnitCost) 
            //                        * (u.BranchPeriodConsumedQty / NULLIF(u.GlobalPeriodConsumedQty, 0))
            //                    WHEN @CostMethod = 3 THEN 
            //                        COALESCE(NULLIF(lifo.CostVal, 0), u.GlobalPeriodConsumedQty * u.FallbackUnitCost)
            //                        * (u.BranchPeriodConsumedQty / NULLIF(u.GlobalPeriodConsumedQty, 0))
            //                END AS LineCost
            //            FROM StockUsagePeriod u
            //            LEFT JOIN #WeightedAvgCalc w ON u.StockId = w.StockId
            //            OUTER APPLY (
            //                SELECT SUM(SliceCost) AS CostVal
            //                FROM (
            //                    SELECT 
            //                        (CASE WHEN u.GlobalConsumedUpToEnd < p.FifoCurrQty THEN u.GlobalConsumedUpToEnd ELSE p.FifoCurrQty END - 
            //                         CASE WHEN u.GlobalConsumedBefore > ISNULL(p.FifoPrevQty, 0) THEN u.GlobalConsumedBefore ELSE ISNULL(p.FifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
            //                    FROM #UnifiedPurchases p
            //                    WHERE p.StockId = u.StockId 
            //                      AND p.FifoCurrQty > u.GlobalConsumedBefore 
            //                      AND ISNULL(p.FifoPrevQty, 0) < u.GlobalConsumedUpToEnd
            //                ) sFifo
            //            ) fifo
            //            OUTER APPLY (
            //                SELECT SUM(SliceCost) AS CostVal
            //                FROM (
            //                    SELECT 
            //                        (CASE WHEN u.GlobalConsumedUpToEnd < p.LifoCurrQty THEN u.GlobalConsumedUpToEnd ELSE p.LifoCurrQty END - 
            //                         CASE WHEN u.GlobalConsumedBefore > ISNULL(p.LifoPrevQty, 0) THEN u.GlobalConsumedBefore ELSE ISNULL(p.LifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
            //                    FROM #UnifiedPurchases p
            //                    WHERE p.StockId = u.StockId 
            //                      AND p.LifoCurrQty > u.GlobalConsumedBefore 
            //                      AND ISNULL(p.LifoPrevQty, 0) < u.GlobalConsumedUpToEnd
            //                ) sLifo
            //            ) lifo
            //            WHERE u.BranchPeriodConsumedQty <> 0
            //        ),
            //        ProductCostSummary AS (
            //            SELECT 
            //                DisplayProductId,
            //                SUM(LineCost) AS TotalProductCost
            //            FROM StockLineCosts
            //            GROUP BY DisplayProductId
            //        )
            //        SELECT 
            //            s.DisplayProductId AS ItemId,
            //            COALESCE(NULLIF(pr.Barcode, ''), NULLIF(cm.Barcode, ''), '-') AS Barcode,
            //            COALESCE(pr.Name, cm.Name, s.FallbackName, N'صنف غير معرف') AS ItemName,
            //            CAST(s.PeriodSoldQty AS DECIMAL(18, 2)) AS SoldQty,
            //            CAST(CASE WHEN s.PeriodSoldQty <> 0 THEN (s.PeriodSalesAmount / s.PeriodSoldQty) ELSE 0 END AS DECIMAL(18, 2)) AS AvgSellPrice,
            //            CAST(s.PeriodSalesAmount AS DECIMAL(18, 2)) AS TotalSales,
            //            CAST(CASE WHEN s.PeriodSoldQty <> 0 THEN (ISNULL(c.TotalProductCost, 0) / s.PeriodSoldQty) ELSE 0 END AS DECIMAL(18, 2)) AS AvgCostPrice,
            //            CAST(ISNULL(c.TotalProductCost, 0) AS DECIMAL(18, 2)) AS TotalCost,
            //            CAST(s.PeriodSalesAmount - ISNULL(c.TotalProductCost, 0) AS DECIMAL(18, 2)) AS NetProfit,
            //            CAST(CASE WHEN s.PeriodSalesAmount > 0 THEN ((s.PeriodSalesAmount - ISNULL(c.TotalProductCost, 0)) / s.PeriodSalesAmount) * 100 ELSE 0 END AS DECIMAL(18, 2)) AS ProfitMarginPercent,
            //            @CostMethod AS AppliedMethod
            //        FROM ProductSalesSummary s
            //        LEFT JOIN ProductCostSummary c ON s.DisplayProductId = c.DisplayProductId
            //        LEFT JOIN tbl_product pr ON s.DisplayProductId = pr.Id AND pr.SysK = @SysK
            //        LEFT JOIN tbl_component cm ON s.DisplayProductId = cm.Id AND cm.SysK = @SysK
            //        WHERE s.PeriodSoldQty <> 0
            //          AND (@SearchText IS NULL OR @SearchText = '' 
            //                OR pr.Name LIKE N'%' + @SearchText + '%' 
            //                OR cm.Name LIKE N'%' + @SearchText + '%'
            //                OR s.FallbackName LIKE N'%' + @SearchText + '%'
            //                OR pr.Barcode = @SearchText
            //                OR cm.Barcode = @SearchText)
            //        ORDER BY NetProfit DESC;
            //    END

            //    -- =========================================================
            //    -- التقرير 2: إجمالي يومي
            //    -- =========================================================
            //    ELSE IF @ReportType = 2
            //    BEGIN
            //        ;WITH DistinctDailySales AS (
            //            SELECT DISTINCT
            //                SaleTransId,
            //                SaleDay,
            //                SoldProductAmount
            //            FROM #ExplodedSales
            //            WHERE ExactDate >= @FromDate
            //              AND (@BranchId IS NULL OR SaleBranchId = @BranchId)
            //        ),
            //        DailySalesTotals AS (
            //            SELECT 
            //                SaleDay,
            //                SUM(SoldProductAmount) AS TotalSales
            //            FROM DistinctDailySales
            //            GROUP BY SaleDay
            //        ),
            //        DailyStockUsage AS (
            //            SELECT 
            //                SaleDay,
            //                StockId,
            //                MAX(FallbackUnitCost) AS FallbackUnitCost,
            //                SUM(CASE WHEN (@BranchId IS NULL OR SaleBranchId = @BranchId) THEN StockConsumedBaseQty ELSE 0 END) AS BranchDayConsumedQty,
            //                SUM(StockConsumedBaseQty) AS GlobalDayConsumedQty
            //            FROM #ExplodedSales
            //            WHERE ExactDate >= @FromDate
            //            GROUP BY SaleDay, StockId
            //            HAVING SUM(CASE WHEN (@BranchId IS NULL OR SaleBranchId = @BranchId) THEN StockConsumedBaseQty ELSE 0 END) <> 0
            //        ),
            //        DailyStockCumulative AS (
            //            SELECT 
            //                d.SaleDay,
            //                d.StockId,
            //                d.FallbackUnitCost,
            //                d.BranchDayConsumedQty,
            //                d.GlobalDayConsumedQty,
            //                ISNULL((SELECT SUM(e.StockConsumedBaseQty) FROM #ExplodedSales e WHERE e.StockId = d.StockId AND e.SaleDay < d.SaleDay), 0) AS GlobalConsumedBeforeDay,
            //                ISNULL((SELECT SUM(e.StockConsumedBaseQty) FROM #ExplodedSales e WHERE e.StockId = d.StockId AND e.SaleDay <= d.SaleDay), 0) AS GlobalConsumedUpToDay
            //            FROM DailyStockUsage d
            //        ),
            //        DailyStockLineCosts AS (
            //            SELECT 
            //                dc.SaleDay,
            //                CASE 
            //                    WHEN @CostMethod = 1 THEN 
            //                        dc.BranchDayConsumedQty * COALESCE(NULLIF(w.AvgBaseCost, 0), dc.FallbackUnitCost)
            //                    WHEN @CostMethod = 2 THEN 
            //                        COALESCE(NULLIF(fifo.CostVal, 0), dc.GlobalDayConsumedQty * dc.FallbackUnitCost)
            //                        * (dc.BranchDayConsumedQty / NULLIF(dc.GlobalDayConsumedQty, 0))
            //                    WHEN @CostMethod = 3 THEN 
            //                        COALESCE(NULLIF(lifo.CostVal, 0), dc.GlobalDayConsumedQty * dc.FallbackUnitCost)
            //                        * (dc.BranchDayConsumedQty / NULLIF(dc.GlobalDayConsumedQty, 0))
            //                END AS LineCost
            //            FROM DailyStockCumulative dc
            //            LEFT JOIN #WeightedAvgCalc w ON dc.StockId = w.StockId
            //            OUTER APPLY (
            //                SELECT SUM(SliceCost) AS CostVal
            //                FROM (
            //                    SELECT 
            //                        (CASE WHEN dc.GlobalConsumedUpToDay < p.FifoCurrQty THEN dc.GlobalConsumedUpToDay ELSE p.FifoCurrQty END - 
            //                         CASE WHEN dc.GlobalConsumedBeforeDay > ISNULL(p.FifoPrevQty, 0) THEN dc.GlobalConsumedBeforeDay ELSE ISNULL(p.FifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
            //                    FROM #UnifiedPurchases p
            //                    WHERE p.StockId = dc.StockId 
            //                      AND p.FifoCurrQty > dc.GlobalConsumedBeforeDay 
            //                      AND ISNULL(p.FifoPrevQty, 0) < dc.GlobalConsumedUpToDay
            //                ) sFifo
            //            ) fifo
            //            OUTER APPLY (
            //                SELECT SUM(SliceCost) AS CostVal
            //                FROM (
            //                    SELECT 
            //                        (CASE WHEN dc.GlobalConsumedUpToDay < p.LifoCurrQty THEN dc.GlobalConsumedUpToDay ELSE p.LifoCurrQty END - 
            //                         CASE WHEN dc.GlobalConsumedBeforeDay > ISNULL(p.LifoPrevQty, 0) THEN dc.GlobalConsumedBeforeDay ELSE ISNULL(p.LifoPrevQty, 0) END) * p.BaseUnitCost AS SliceCost
            //                    FROM #UnifiedPurchases p
            //                    WHERE p.StockId = dc.StockId 
            //                      AND p.LifoCurrQty > dc.GlobalConsumedBeforeDay 
            //                      AND ISNULL(p.LifoPrevQty, 0) < dc.GlobalConsumedUpToDay
            //                ) sLifo
            //            ) lifo
            //        ),
            //        DailyCostTotals AS (
            //            SELECT 
            //                SaleDay,
            //                SUM(LineCost) AS TotalCost
            //            FROM DailyStockLineCosts
            //            GROUP BY SaleDay
            //        )
            //        SELECT 
            //            CONVERT(VARCHAR(10), s.SaleDay, 111) AS DayDate,
            //            CAST(s.TotalSales AS DECIMAL(18, 2)) AS TotalSales,
            //            CAST(ISNULL(c.TotalCost, 0) AS DECIMAL(18, 2)) AS TotalCost,
            //            @CostMethod AS AppliedMethod
            //        FROM DailySalesTotals s
            //        LEFT JOIN DailyCostTotals c ON s.SaleDay = c.SaleDay
            //        ORDER BY s.SaleDay ASC;
            //    END

            //    -- تنظيف الجداول المؤقتة في النهاية
            //    DROP TABLE #UnifiedPurchases;
            //    DROP TABLE #WeightedAvgCalc;
            //    DROP TABLE #ExplodedSales;
            //END
            //";
            #endregion

            commandText = @"
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

IF OBJECT_ID(N'[dbo].[UserSubscription]', N'U') IS NULL
BEGIN
   CREATE TABLE [dbo].[UserSubscription](
	[Id] [int] NOT NULL,
	[SysK] [nvarchar](50) NOT NULL,
	[CompanyId] [int] NOT NULL,
	[RequestId] [int] NOT NULL,
	[Serial] [nvarchar](20) NOT NULL,
	[LicenseTypeId] [int] NOT NULL,
	[PricingId] [int] NOT NULL,
	[StatusId] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[LastModifiedDate] [datetime] NULL,
	[SyssLd] [datetime] NULL,
	[LastActionUserId] [nvarchar](50) NULL,
	[CreatedUserId] [nvarchar](50) NULL,
	[IsDeleted] [bit] NULL,
     CONSTRAINT [PK_UserSubscription] PRIMARY KEY CLUSTERED 
    (
        [Id] ASC,
        [SysK] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY];

    ALTER TABLE [dbo].[UserSubscription] WITH NOCHECK ADD CONSTRAINT [FK_UserSubscription_tbl_Company]
    FOREIGN KEY ([CompanyId], [SysK])
    REFERENCES [dbo].[tbl_Company] ([Id], [SysK]);

    ALTER TABLE [dbo].[UserSubscription] CHECK CONSTRAINT [FK_UserSubscription_tbl_Company];
END";
            ExcuteNonQuery(Con, commandText);

            commandText = "ALTER TABLE Permissions ALTER COLUMN NameEn NVARCHAR(100) NULL;";
            ExcuteNonQuery(Con, commandText);
        }

        private static void ExcuteNonQuery(SqlConnection con, string commandText)
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                using (SqlCommand command = new SqlCommand(commandText, con))
                {
                    command.CommandTimeout = 0;
                    command.ExecuteNonQuery();
                }
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}
