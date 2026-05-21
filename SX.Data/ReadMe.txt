1. Sql命令文件的索引文件地址及配置说明（只有配置到索引文件中的数据文件中的Sql命令才会被程序读到。）
	[程序根目录]/Config/Data/DataFiles.config

	文件配置如下：
	<files>
	  <add>User.config</add>
	  <add>file2.config</add>
	  <add>[相对于“[程序根目录]/Config/Data”目录的文件地址]</add>
	</files>

2.Sql命令文件的内容是类型为“SX.Data.DbCommandInfoList”的对象的xml 序列化结果,格式如：

<?xml version="1.0" encoding="utf-8"?>
<DbCommands  xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
  <DbCommandInfo  Name="InsertUser" ConnectionName="UserSystem" CommandType="Text">
    <CommandText>
      <![CDATA[ 
      INSERT INTO [UserSystem].[dbo].[User]
([Email]
,[Password]
,[UserName]
,[Name])
VALUES 
(
 @Email
,@Password
,@UserName
,@Name
)
SELECT SCOPE_IDENTITY() ID
 ]]>
    </CommandText>
    <Parameters>
      <Parameter Name="@Email" DbType="String" Direction="Input" />
      <Parameter Name="@Password" DbType="String" Direction="Input" />
      <Parameter Name="@UserName" DbType="String" Direction="Input" />
      <Parameter Name="@Name" DbType="String" Direction="Input" />
      <Parameter Name="@Role_ID" DbType="Int32" Direction="Input" />
      <Parameter Name="@Role_Name" DbType="String" Direction="Input" />
      <Parameter Name="@Role_Code" DbType="String" Direction="Input" />
      <Parameter Name="@Role_Description" DbType="String" Direction="Input" />
    </Parameters>
  </DbCommandInfo>

  <DbCommandInfo   Name="GetUserByID" ConnectionName="UserSystem" CommandType="Text">
    <CommandText>
      <![CDATA[ 
SELECT u.[ID]
      ,u.[Email]
      ,u.[Password]
      ,u.[UserName]
      ,u.[Name]
      ,r.[ID]           [Role.ID]
      ,r.[Name]         [Role.Name]
      ,r.[Code]         [Role.Code]
      ,r.[Description]  [Role.Description]
  FROM [UserSystem].[dbo].[User] u,[UserSystem].[dbo].[Role] r
  WHERE u.ID = @ID 
 ]]>
    </CommandText>
    <Parameters>
      <Parameter Name="@ID" DbType="Int32" Direction="Input" />
    </Parameters>
  </DbCommandInfo>

  <DbCommandInfo   Name="QueryUser" ConnectionName="UserSystem" CommandType="Text">
    <CommandText>
      <![CDATA[ 
SELECT u.[ID]
      ,u.[Email]
      ,u.[Password]
      ,u.[UserName]
      ,u.[Name]
      ,r.[ID]           [Role.ID]
      ,r.[Name]         [Role.Name]
      ,r.[Code]         [Role.Code]
      ,r.[Description]  [Role.Description]
  FROM [UserSystem].[dbo].[User] u,[UserSystem].[dbo].[Role] r
  {#ConditionString#}
 ]]>
    </CommandText>
    <Parameters>
      <Parameter Name="@ID" DbType="Int32" Direction="Input" />
    </Parameters>
  </DbCommandInfo>
</DbCommands>