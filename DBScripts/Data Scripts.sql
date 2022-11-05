USE NiyojakDevDB;

INSERT INTO AppVersion(VersionNumber, VersionName, LaunchDate) VALUES ('1.0-Draft','Work In Progress','2020-12-01');

INSERT INTO PraantMaster (PraantCode, PraantName,LogoFilePath, SubscribeDate,Culture) VALUES ('konkan', 'Konkan Praant','~/Images/Logo/SadyaSthitiLogo.png', '2020-08-01','en-US');

Select @PraantID := PraantID from PraantMaster Where PraantCode = 'konkan';

/* Module Master Entries */
INSERT INTO ModuleMaster (ModuleName, Description, ModifiedDate) VALUES
('Admin', 'Admin', GETDATE())
,('Masters', 'Masters', GETDATE());

/*Praant Module*/
INSERT INTO PraantModule (PraantID, ModuleID, IsActive) 
VALUES 
 (@PraantID, (SELECT ModuleID FROM ModuleMaster WHERE ModuleName='Admin'), 1)
 ,(@PraantID, (SELECT ModuleID FROM ModuleMaster WHERE ModuleName='Masters'), 1);

/* Page Master Entries */
INSERT INTO PageMaster (PageName, PageURL, ModuleID, SiteMapPath,RouteURL, ModifiedDate) VALUES  
('Change Password', '~/ChangePassword.aspx', (SELECT ModuleID FROM ModuleMaster WHERE ModuleName='Admin'), '', 'ChangePassword', GETDATE())
, ('Roles','~/Admin/Roles.aspx',(select ModuleID from ModuleMaster where ModuleName='Admin'),'Admin >> Roles','Roles', GETDATE())
, ('Search User', '~/Admin/User/SearchUser.aspx',(select ModuleID from ModuleMaster where ModuleName='Admin'), 'Admin >> User >> Search User','SearchUser', GETDATE())
, ('User Basic Info','~/Admin/User/UserBasicInfo.aspx',(SELECT ModuleID FROM ModuleMaster WHERE ModuleName='Admin'),'Admin >> User >> User Basic Info','UserBasicInfo', GETDATE())
, ('User Manager','~/Admin/User/UserManager.aspx',(SELECT ModuleID FROM ModuleMaster WHERE ModuleName='Admin'), 'Admin >> User >> User Manager','UserManager', GETDATE())
, ('User Role','~/Admin/User/UserRole.aspx',(SELECT ModuleID FROM ModuleMaster WHERE ModuleName='Admin'), 'Admin >> User >> User Role','UserRole', GETDATE())
, ('User Page Rights','~/Admin/User/UserPage.aspx',(SELECT ModuleID FROM ModuleMaster WHERE ModuleName='Admin'),'Admin >> User >> User Page Rights','UserPageRights', GETDATE())
, ('Praant Data','~/Admin/PraantData.aspx',(select ModuleID from ModuleMaster where ModuleName='Admin'),'Admin >> Praant Data','PraantData', GETDATE())
, ('Geo-Levels','~/Master/GeoLevel.aspx',(select ModuleID from ModuleMaster where ModuleName='Masters'),'Master >> Geo-Levels','GeoLevels', GETDATE())
, ('Daayitva','~/Master/Daayitva.aspx',(select ModuleID from ModuleMaster where ModuleName='Masters'),'Master >> Daayitva','Daayitva', GETDATE())
,('Geo-Units','~/Master/GeoUnit.aspx',(select ModuleID from ModuleMaster where ModuleName='Masters'),'Master >> Geo-Units','GeoUnits', GETDATE())
,('Reports','~/Report/Reports.aspx',(select ModuleID from ModuleMaster where ModuleName='Admin'),'Reports','Reports', GETDATE());

/* Menu Master Entries */
INSERT INTO MenuMaster (PraantID, ParentMenuID, MenuName, PageID, DisplayOrder, ModifiedDate)
VALUES (@PraantID, null, 'Admin', NULL, 1, GETDATE())
,(@PraantID, null, 'Masters', NULL, 2, GETDATE())
,(@PraantID, null, 'Reports', (SELECT PageID FROM PageMaster WHERE PageName='Reports'), 3, GETDATE());

set @MenuIDAdmin=(SELECT MenuID FROM MenuMaster WHERE  ParentMenuID is null AND MenuName='Admin');
set @MenuIDMasters=(SELECT MenuID FROM MenuMaster WHERE  ParentMenuID is null AND MenuName='Masters');

INSERT INTO MenuMaster(PraantID, ParentMenuID,MenuName,PageID,DisplayOrder, ModifiedDate) VALUES 
 (@PraantID, @MenuIDAdmin, 'Roles',(SELECT PageID FROM PageMaster WHERE PageName='Roles'),1, GETDATE())
,(@PraantID, @MenuIDAdmin, 'Search User', (SELECT PageID FROM PageMaster WHERE PageName='Search User'), 2, GETDATE())
,(@PraantID, @MenuIDAdmin, 'Praant Data', (SELECT PageID FROM PageMaster WHERE PageName='Praant Data'), 3, GETDATE())
,(@PraantID, @MenuIDMasters, 'Geo-Levels', (SELECT PageID FROM PageMaster WHERE PageName='Geo-Levels'), 1, GETDATE())
,(@PraantID, @MenuIDMasters, 'Daayitva', (SELECT PageID FROM PageMaster WHERE PageName='Daayitva'), 2, GETDATE())
,(@PraantID, @MenuIDMasters, 'Geo-Units', (SELECT PageID FROM PageMaster WHERE PageName='Geo-Units'), 3, GETDATE());
/*User Master*/

INSERT INTO UserMaster ( PraantID, UserName, Password, Name, IsFirstPassword, IsLocked, ModifiedDate) 
VALUES 
(@PraantID, 'amey', 'abcd', 'Amey Karangutkar', 0, 0, GETDATE())
,(@PraantID, 'vinay', 'abcd', 'Vinay Soman', 0, 0, GETDATE());

/*Role Master*/
INSERT INTO RoleMaster ( RoleName, Description, ModifiedDate,PraantID)
VALUES ('Admin','Administrator', GETDATE(),@PraantID);

Select @UserID := UserID from UserMaster Where UserName = 'amey' AND  PraantID = @PraantID;

Select @AdminRole := RoleID from RoleMaster WHERE RoleName = 'Admin' and PraantID = @PraantID;

/*User Role Master*/
INSERT INTO `UserRole` (`PraantID`, `UserID`, `RoleID`, `IsActive`) VALUES (@PraantID, @UserID, @AdminRole, 1);

/*Role Page Master*/
INSERT INTO `RolePage` (`PraantID`, `RoleID`, `PageID`, `IsActive`) VALUES (@PraantID, @AdminRole, (SELECT PageID FROM PageMaster WHERE PageName='Change Password'), 1);
INSERT INTO `RolePage` (`PraantID`, `RoleID`, `PageID`, `IsActive`) VALUES (@PraantID, @AdminRole, (SELECT PageID FROM PageMaster WHERE PageName='Roles'), 1);
INSERT INTO `RolePage` (`PraantID`, `RoleID`, `PageID`, `IsActive`) VALUES (@PraantID, @AdminRole, (SELECT PageID FROM PageMaster WHERE PageName='Search User'), 1);
INSERT INTO `RolePage` (`PraantID`, `RoleID`, `PageID`, `IsActive`) VALUES (@PraantID, @AdminRole, (SELECT PageID FROM PageMaster WHERE PageName='User Basic Info'), 1);
INSERT INTO `RolePage` (`PraantID`, `RoleID`, `PageID`, `IsActive`) VALUES (@PraantID, @AdminRole, (SELECT PageID FROM PageMaster WHERE PageName='User Manager'), 1);
INSERT INTO `RolePage` (`PraantID`, `RoleID`, `PageID`, `IsActive`) VALUES (@PraantID, @AdminRole, (SELECT PageID FROM PageMaster WHERE PageName='User Role'), 1);
INSERT INTO `RolePage` (`PraantID`, `RoleID`, `PageID`, `IsActive`) VALUES (@PraantID, @AdminRole, (SELECT PageID FROM PageMaster WHERE PageName='User Page Rights'), 1);

/* User Page Entries */
INSERT INTO UserPage(PraantID, UserID, PageID,ViewEnabled,AddEnabled,EditEnabled, ModifiedDate) VALUES 
  (@PraantID, @UserID,(SELECT PageID FROM PageMaster WHERE PageName='Change Password'),1,1,1, GETDATE())
, (@PraantID, @UserID,(SELECT PageID FROM PageMaster WHERE PageName='Roles'),1,1,1, GETDATE())
, (@PraantID, @UserID,(SELECT PageID FROM PageMaster WHERE PageName='Search User'),1,1,1, GETDATE())
, (@PraantID, @UserID,(SELECT PageID FROM PageMaster WHERE PageName='User Basic Info'),1,1,1, GETDATE())
, (@PraantID, @UserID,(SELECT PageID FROM PageMaster WHERE PageName='User Manager'),1,1,1, GETDATE())
, (@PraantID, @UserID,(SELECT PageID FROM PageMaster WHERE PageName='User Role'),1,1,1, GETDATE())
, (@PraantID, @UserID,(SELECT PageID FROM PageMaster WHERE PageName='User Page Rights'),1,1,1, GETDATE());


/* Static Master Entries */
INSERT INTO StaticMaster ( PraantID, EntityType, Code, CodeForDisplay,CodeForDisplayMarathi,CodeForDisplayHindi, DisplaySequence, IsActive, ModifiedDate) VALUES 
( @PraantID, 'SewaVastiNecessity', 'Education', 'Education', N'शिक्षण', N'शिक्षा', 1,1,GETDATE()),
( @PraantID, 'SewaVastiNecessity', 'Health', 'Health', N'आरोग्य', N'आरोग्य', 1,1,GETDATE()),
( @PraantID, 'SewaVastiNecessity', 'Social', 'Social', N'सामाजिक', N'सामाजिक', 1,1,GETDATE()),
( @PraantID, 'SewaVastiNecessity', 'Self Reliance', 'Self Reliance', N'स्वावलंबन', N'स्वावलंबन', 1,1,GETDATE()),

( @PraantID, 'MotherTongue', 'Assamese', 'Assamese', N'आसामी', N'असमिया', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Bengali', 'Bengali', N'बंगाली', N'बांग्ला', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Bodo', 'Bodo', N'बोडो', N'बोडो', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Dogri', 'Dogri', N'डोगरी', N'डोगरी', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Kannada', 'Kannada', N'कन्नड', N'कन्नड', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Kashmiri', 'Kashmiri', N'काश्मिरी', N'काश्मिरी', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Maithili', 'Maithili', N'मैथिली', N'मैथिली', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Malayalam', 'Malayalam', N'मल्याळम', N'मल्याळम', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Manipuri', 'Manipuri', N'मणिपुरी', N'मणिपुरी', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Nepali', 'Nepali', N'नेपाळी', N'नेपाली', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Odia', 'Odia', N'ओरिया', N'ओरिया', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Punjabi', 'Punjabi', N'पंजाबी', N'पंजाबी', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Sanskrit', 'Sanskrit', N'संस्कृत', N'संस्कृत', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Santali', 'Santali', N'संथाळी', N'संताली', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Sindhi', 'Sindhi', N'सिंधी', N'सिंधी', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Tamil', 'Tamil', N'तामिळ', N'तमिल', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Telugu', 'Telugu', N'तेलगु', N'तेलगु', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Urdu', 'Urdu', N'उर्दु', N'उर्दु', 1,1,GETDATE()),

( @PraantID, 'MotherTongue', 'Marathi', 'Marathi','मराठी','मराठी', 1,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Hindi', 'Hindi','हिंदी','हिंदी', 2,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Gujrathi', 'Gujrathi','गुजराती','गुजराती', 3,1,GETDATE()),
( @PraantID, 'MotherTongue', 'Other', 'Other','अन्य','अन्य', 1,1,GETDATE()),

( @PraantID, 'SocialOrganizationAreaOfOperation', 'Education', 'Education', N'शिक्षण', N'शिक्षा', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Health', 'Health', N'आरोग्य', N'आरोग्य', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Women Empowerment', 'Women Empowerment', N'महिला सबलीकरण', N'महिला सबलीकरण', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Legal', 'Legal', N'कायदा', N'विधी', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Social Awareness', 'Social Awareness', N'जन जागरण', N'जन जागरण', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Self Reliance', 'Self Reliance', N'स्वावलंबन', N'स्वावलंबन', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Sewa', 'Sewa', N'सेवा', N'सेवा', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Samajik', 'Samajik', N'सामाजिक', N'सामाजिक', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Dharmik/Adhyatmik', 'Dharmik/Adhyatmik', N'धार्मिक/अध्यात्मिक', N'धार्मिक/अध्यात्मिक', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Dnyati', 'Dnyati', N'ज्ञाती संस्था', N'ज्ञाती संस्था', 1,1,GETDATE()),
( @PraantID, 'SocialOrganizationAreaOfOperation', 'Other', 'Other', N'अन्य', N'अन्य', 1,1,GETDATE()),


( @PraantID, 'AreaOfInterest', 'Physical Exercise', 'Physical Exercise', N'व्यायाम', N'व्यायाम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Individual Sports', 'Individual Sports', N'व्यक्तिगत खेळ', N'व्यक्तिगत खेल', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Team Sports', 'Team Sports', N'सामूहिक खेळ', N'सामूहिक खेल', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Books Reading', 'Books Reading', N'पुस्तक वाचन', N'पुस्तके पढना', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Education', 'Education', N'शिक्षण क्षेत्र संबंधी काम', N'शिक्षा क्षेत्र संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Health', 'Health', N'आरोग्य क्षेत्र संबंधी काम', N'आरोग्य क्षेत्र संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Self-Reliance', 'Self-Reliance', N'स्वावलंबन संबंधी काम', N'स्वावलंबन संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Social Media', 'Social Media', N'संवाद माध्यम संबंधी', N'संवाद माध्यम संबंधी', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Environment Conservation', 'Environment Conservation', N'पर्यावरण संबंधी काम', N'पर्यावरण संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Gou-Sewa', 'Gou-Sewa', N'गोसेवा संबंधी काम', N'गोसेवा संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Graam Vikas', 'Graam Vikas', N'ग्राम विकास संबंधी काम', N'ग्राम विकास संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Kutumba Prabodhan', 'Kutumba Prabodhan', N'कुटुंब प्रबोधन संबंधी काम', N'कुटुंब प्रबोधन संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Saagari Suraksha', 'Saagari Suraksha', N'सागरी सुरक्षा संबंधी काम', N'सागरी सुरक्षा संबंधी काम', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Social-Historical Research', 'Social-Historical Research', N'सामाजिक/ऐतिहासिक विषयांत संशोधन', N'सामाजिक/ऐतिहासिक विषयोंमे संशोधन', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Social Events', 'Social Events', N'सामाजिक उपक्रमात सहभाग', N'सामाजिक उपक्रममोंमे सहभाग', 1,1,GETDATE()),
( @PraantID, 'AreaOfInterest', 'Other', 'Other', N'अन्य', N'अन्य', 1,1,GETDATE()),

( @PraantID, 'AreaOfExpertise', 'Singinig', 'Singing', N'गायन', N'गायन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Playing Music', 'Playing Music', N'वादन', N'वादन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Acting', 'Acting', N'अभिनय', N'अभिनय', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Painting', 'Painting', N'चित्रकला', N'चित्रकला', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Defense', 'Defense', N'युद्धकला', N'युद्धकला', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Video Editing', 'Video Editing', N'वीडियो संपादन', N'वीडियो संपादन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Graphic Design', 'Graphic Design', N'ग्राफिक डिझाईन', N'ग्राफिक डिजाईन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'HR Development', 'HR Development', N'मानव संसाधन प्रबंधन', N'मानव संसाधन प्रबंधन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Education/Training', 'Education/Training', N'शिक्षण/प्रशिक्षण', N'शिक्षण/प्रशिक्षण', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Social Networking', 'Social Networking', N'सोशल नेटवर्किंग', N'सोशल नेटवर्किंग', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Writing/Blogging', 'Writing/Blogging', N'लेखन/ब्लॉग लिहिणे', N'लेख/ब्लॉग लिखना', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'IT/Web Design', 'IT/Web Design', N'आय.टी./वेब डिझाईन', N'आईटी/वेब डिजाईन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Prashasanik Sampark', 'Prashasanik Sampark', N'प्रशासनिक संपर्क', N'प्रशासनिक संपर्क', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Legal Advise', 'Legal Advise', N'कायद्याविषयी मार्गदर्शन', N'विधिक मार्गदर्शन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Story-telling', 'Story-telling', N'कथा-कथन', N'कहानी कथन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Agriculture', 'Agriculture', N'कृषि संबंधी विषय', N'कृषि संबंधी विषय', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Content Generation', 'Content Generation', N'सोशल मीडिया सामग्री निर्माण', N'सोशल मीडिया सामग्री निर्माण', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Counselling', 'Counselling', N'समुपदेशन', N'समुपदेशन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Awareness Campaign', 'Awareness Campaign', N'जागरूकता अभियान', N'जागरूकता अभियान', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Social Media', 'Social Media', N'सोशल मीडिया प्रबंधन', N'सोशल मीडिया प्रबंधन', 1,1,GETDATE()),
( @PraantID, 'AreaOfExpertise', 'Other', 'Other', N'अन्य', N'अन्य', 1,1,GETDATE()),

( @PraantID, 'WeeklyOffCycle', 'Fixed', 'Fixed', 'कायम', 'कायम', 1,1,GETDATE()),
( @PraantID, 'WeeklyOffCycle', 'Rotating', 'Rotating', 'चक्रीय', 'चक्रीय', 2,1,GETDATE()),

( @PraantID, 'EventType', 'Baithak', 'Baithak', 'बैठक', 'बैठक', 1,1,GETDATE()),
( @PraantID, 'EventType', 'Varga', 'Varga', 'वर्ग', 'वर्ग', 2,1,GETDATE()),
( @PraantID, 'EventType', 'Utsav', 'Utsav', 'उत्सव', 'उत्सव', 3,1,GETDATE()),
( @PraantID, 'EventType', 'Sahal', 'Sahal', 'सहल', 'सहल', 4,1,GETDATE()),
( @PraantID, 'EventType', 'Other', 'Other', 'अन्य', 'अन्य', 5,1,GETDATE()),

( @PraantID, 'SoochiStatus', 'Active', 'Active', 'उपयोगात आहे', 'उपयोगमें है', 1,1,GETDATE()),
( @PraantID, 'SoochiStatus', 'Inactive', 'Inactive', 'उपयोगात नाही', 'उपयोगमें नही', 1,1,GETDATE()),
( @PraantID, 'ShaakhaaExperienceYear', 'None', 'None', 'अनुभव नाही', 'अनुभव नहीं', 1,1,GETDATE()),
( @PraantID, 'ShaakhaaExperienceYear', 'OneYear', 'One Year','एक वर्ष', 'एक वर्ष', 2,1,GETDATE()),
( @PraantID, 'ShaakhaaExperienceYear', 'TwoYear', 'Two Years', 'दोन वर्ष',  'दो वर्ष', 3,1,GETDATE()),
( @PraantID, 'ShaakhaaExperienceYear', 'ThreeYear', 'Three Years', 'तीन वर्ष',  'तीन वर्ष', 4,1,GETDATE()),
( @PraantID, 'ShaakhaaExperienceYear', 'MoreThanThreeYear', 'More Than Three Years', 'तीन वर्षांहून अधिक',  'तीन वर्षसे अधिक', 5,1,GETDATE()),

( @PraantID, 'JoinRSSStatus', 'RecordCreated', 'Record Created','Record Created', 'Record Created', 1,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'ContactByPhone', 'Contact By Phone','Contact By Phone', 'Contact By Phone', 2,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'ContactInPerson', 'Contact In Person','Contact In Person', 'Contact In Person', 3,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'AttendedActivity', 'Attended Activity','Attended Activity', 'Attended Activity', 4,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'DaayitvaTaken', 'Daayitva Taken','Daayitva Taken', 'Daayitva Taken', 5,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'NotInterested', 'Not Interested','Not Interested', 'Not Interested', 6,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'IncorrectBhaag', 'Incorrect Bhaag','Incorrect Bhaag', 'Incorrect Bhaag', 7,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'ShiftedWithinPraant', 'Shifted Within Praant','Shifted Within Praant', 'Shifted Within Praant', 8,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'ShiftedOutsidePraant', 'Shifted Outside Praant','Shifted Outside Praant', 'Shifted Outside Praant', 9,1,GETDATE()),
( @PraantID, 'JoinRSSStatus', 'Closed', 'Closed','Closed', 'Closed', 10,1,GETDATE()),

( @PraantID, 'GhoshVishay', 'Vanshi', 'Vanshi','वंशी', 'वंशी', 1,1,GETDATE()),
( @PraantID, 'GhoshVishay', 'Venu', 'Venu','वेणू', 'वेणू', 2,1,GETDATE()),
( @PraantID, 'GhoshVishay', 'Aanak', 'Aanak','आनक', 'आनक', 3,1,GETDATE()),
( @PraantID, 'GhoshVishay', 'Shankha', 'Shankha','शंख', 'शंख', 4,1,GETDATE()),
( @PraantID, 'GhoshVishay', 'Naagaanga', 'Naagaanga','नागांग', 'नागांग', 5,1,GETDATE()),
( @PraantID, 'GhoshVishay', 'Turya', 'Turya','तूर्य', 'तूर्य', 6,1,GETDATE()),
( @PraantID, 'GhoshVishay', 'Swarada', 'Swarada','स्वरद', 'स्वरद', 7,1,GETDATE()),
( @PraantID, 'GhoshVishay', 'Gomukha', 'Gomukha','गोमुख', 'गोमुख', 8,1,GETDATE()),
( @PraantID, 'ShaaririkVishay', 'Danda', 'Danda','दंड', 'दंड', 1,1,GETDATE()),
( @PraantID, 'ShaaririkVishay', 'DandaYuddha', 'Danda-Yuddha','दंडयुद्ध', 'दंडयुद्ध', 1,1,GETDATE()),
( @PraantID, 'ShaaririkVishay', 'Yogaasan', 'Yogaasan','योगासन', 'योगासन', 1,1,GETDATE()),
( @PraantID, 'ShaaririkVishay', 'YogaChaap', 'Yoga-Chaap','योगचाप', 'योगचाप', 1,1,GETDATE()),
( @PraantID, 'ShaaririkVishay', 'Niyuddha', 'Niyuddha','नियुद्ध', 'नियुद्ध', 1,1,GETDATE()),
( @PraantID, 'ShaaririkVishay', 'PadaVinyaas', 'Pada-Vinyaas','पदविन्यास', 'पदविन्यास', 1,1,GETDATE()),
( @PraantID, 'ShaaririkVishay', 'Yog', 'Yog','योग', 'योग', 7,1,GETDATE()),

( @PraantID, 'Gender', 'Male', 'Male','पुरुष', 'पुरुष', 1,1,GETDATE()),
( @PraantID, 'Gender', 'Female', 'Female','महिला', 'महिला', 2,1,GETDATE()),
( @PraantID, 'Gender', 'Other', 'Other','अन्य','अन्य', 3,1,GETDATE()),
( @PraantID, 'DaayitvaFor', 'Sangha', 'Sangha','संघ','संघ', 1,1,GETDATE()),
( @PraantID, 'DaayitvaFor', 'Gatividhi', 'Gatividhi','गातिविधी','गातिविधी', 2,1,GETDATE()),
( @PraantID, 'DaayitvaFor', 'Aayaam', 'Aayaam','आयम','आयम', 3,1,GETDATE()),
( @PraantID, 'DaayitvaFor', 'SanghaPreritSansthaa', 'Sangha-Prerit Sansthaa/Sangathan','संघ-प्रेरित संस्था/संघटना','संघ-प्रेरित संस्था/संगठन', 3,1,GETDATE()),
( @PraantID, 'DaayitvaFor', 'OtherSocialOrganization', 'Other Social Organization','अन्य सामाजिक संस्था','अन्य सामाजिक संस्था', 4,1,GETDATE()),
( @PraantID, 'PreferredLanguage', 'Marathi', 'Marathi','मराठी','मराठी', 1,1,GETDATE()),
( @PraantID, 'PreferredLanguage', 'English', 'English','इंग्रजी','इंग्रजी', 2,1,GETDATE()),
( @PraantID, 'BloodGroup', 'O+', 'O+','O+','O+', 1,1,GETDATE()),
( @PraantID, 'BloodGroup', 'O-', 'O-','O-','O-', 2,1,GETDATE()),
( @PraantID, 'BloodGroup', 'A+', 'A+','A+','A+', 3,1,GETDATE()),
( @PraantID, 'BloodGroup', 'A-', 'A-','A-','A-', 4,1,GETDATE()),
( @PraantID, 'BloodGroup', 'B+', 'B+','B+','B+', 5,1,GETDATE()),
( @PraantID, 'BloodGroup', 'B-', 'B-','B-','B-', 6,1,GETDATE()),
( @PraantID, 'BloodGroup', 'AB+', 'AB+','AB+','AB+', 7,1,GETDATE()),
( @PraantID, 'BloodGroup', 'AB-', 'AB-','AB-','AB-', 8,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'School Student', 'School Student','शालेय विद्यार्थी','शालेय विद्यार्थी', 1,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Jr College', 'Jr College Student','कनिष्ठ महाविद्यालयीन विद्यार्थी', 'कनिष्ठ महाविद्यालयीन विद्यार्थी', 2,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Senior College', 'Senior College Student','ज्येष्ठ महाविद्यालयीन विद्यार्थी', 'वरिष्ठ महाविद्यालयीन विद्यार्थी', 3,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Correspondence Course', 'Correspondence Course','दूरस्थ शिक्षण', 'पत्राचार द्वारा', 4,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Post Graduate', 'Post Graduate','पदव्युत्तर', 'पदव्युत्तर', 5,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Government Employee', 'Government Employee','सरकारी कर्मचारी', 'सरकारी कर्मचारी', 6,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Private Company', 'Private Company','खाजगी कंपनी', 'खाजगी कंपनी', 7,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Business', 'Business','व्यवसाय', 'व्यवसाय', 8,1,GETDATE()),
( @PraantID, 'OccupationCategory', 'Retired', 'Retired','सेवानिवृत्त', 'सेवानिवृत्त', 9,1,GETDATE()),
( @PraantID, 'OccupationProgram', 'Engineering', 'Engineering','अभियांत्रिकी', 'अभियांत्रिकी', 1,1,GETDATE()),
( @PraantID, 'OccupationProgram', 'Doctor', 'Doctor','डॉक्टर','डॉक्टर', 2,1,GETDATE()),
( @PraantID, 'OccupationProgram', 'CA', 'Chartered Accountant','सनदी लेखापाल', 'सनदी लेखापाल', 3,1,GETDATE()),
( @PraantID, 'OccupationProgram', 'CS', 'Company Secratary','कंपनी सेक्रेटरी', 'कंपनी सेक्रेटरी', 4,1,GETDATE()),
( @PraantID, 'OccupationProgram', 'Bcom', 'Bcom','बीकॉम', 'बीकॉम', 5,1,GETDATE()),
( @PraantID, 'OccupationProgram', 'Bsc', 'Bsc','बीएससी', 'बीएससी', 6,1,GETDATE()),
( @PraantID, 'ShaakhaaFrequency', 'Daily', 'Shaakhaa','शाखा', 'शाखा', 1,1,GETDATE()),
( @PraantID, 'ShaakhaaFrequency', 'Weekly', 'Saaptaahik Milan','साप्ताहिक मीलन', 'साप्ताहिक मीलन', 2,1,GETDATE()),
( @PraantID, 'ShaakhaaFrequency', 'Monthly', 'Maasik Milan','मासिक मीलन', 'मासिक मीलन', 3,1,GETDATE()),
( @PraantID, 'ShaakhaaVayogat', 'Baal', 'Baal','बाल', 'बाल', 1,1,GETDATE()),
( @PraantID, 'ShaakhaaVayogat', 'Tarun Vidyaarthi', 'Tarun Vidyaarthi','तरुण विद्यार्थी', 'तरुण विद्यार्थी', 2,1,GETDATE()),
( @PraantID, 'ShaakhaaVayogat', 'Sanyukta', 'Sanyukta','संयुक्त', 'संयुक्त', 3,1,GETDATE()),
( @PraantID, 'ShaakhaaVayogat', 'Tarun Vyavasaayee', 'Tarun Vyavasaayee','तरुण व्यवसायी', 'तरुण व्यवसायी', 4,1,GETDATE()),
( @PraantID, 'ShaakhaaVayogat', 'Proudh Vyavasaayee', 'Proudh Vyavasaayee','वयस्कर व्यवसायी', 'वयस्कर व्यवसायी', 5,1,GETDATE()),

( @PraantID, 'ShaakhaaStatus', 'On-Going', 'On-Going','चालू आहे', 'चालू आहे', 1,1,GETDATE()),
( @PraantID, 'ShaakhaaStatus', 'Sankalpit', 'Sankalpit','संकल्पित', 'संकल्पित', 2,1,GETDATE()),
( @PraantID, 'ShaakhaaStatus', 'Discontinued', 'Discontinued','बंद', 'बंद', 3,1,GETDATE()),
( @PraantID, 'VisheshVyaktiCategory', 'Swayamsevak', 'Swayamsevak','स्वयंसेवक', 'स्वयंसेवक', 1,1,GETDATE()),
( @PraantID, 'VisheshVyaktiCategory', 'SanghaPreritSanstha', 'Sangha Prerit Sanstha','संघ प्रेरित संस्था','संघ प्रेरित संस्था', 2,1,GETDATE()),
( @PraantID, 'VisheshVyaktiCategory', 'Other', 'Other','अन्य', 'अन्य', 3,1,GETDATE());

INSERT INTO SanghaPreritSansthaa(PraantID,SansthaaName, ModifiedBy) VALUES
(@PraantID,'Keshav Srushtee',2)
,(@PraantID,'Thane Janata Sahakari Bank',2)
,(@PraantID,'Kalyan Janata Sahakari Bank',2)
,(@PraantID,'Sankalp',2)
,(@PraantID,'Rashtriya Shikshan Sanshodhan Sanstha',2)
,(@PraantID,'Raygad Smarak Samiti',2)
,(@PraantID,'Sewa Sahayog',2)
,(@PraantID,'Poorva Seema Vikas Pratishthan',2)
,(@PraantID,'Golavali Prakalp',2)
,(@PraantID,'Hindu Sewa Sangha',2)
,(@PraantID,'Sahyadri Adivasi Bahuvidh Sewa Sangha',2)
,(@PraantID,'Oka Vanoushadhi',2)
,(@PraantID,'Dombivali Nagari Sahakari Bank',2)
,(@PraantID,'Dr Hedgewar Prakalp',2)
,(@PraantID,'Janakalyan Bank',2)
,(@PraantID,'Nana Palkar Smruti Samiti',2)
,(@PraantID,'Vatsalya Trust',2)
,(@PraantID,'Janasewa Bank',2)
,(@PraantID,'Samatol Foundation',2)
,(@PraantID,'Vishwa Adhyayan Kendra',2)
,(@PraantID,'Chhatrapati Shikshan Mandal',2)
,(@PraantID,'Vivekanand Education Society',2)
,(@PraantID,'Jammu Kashmir Study Center',2)
,(@PraantID,'Samarasata Sahitya Parishad',2)
,(@PraantID,'Samarasata Adhyayan Kendra',2)
,(@PraantID,'Rambhau Mhalagi Prabodhini',2)
,(@PraantID,'Tarun Bharat',2)
,(@PraantID,'Akhil Bharatiya Sindhu Sabha',2)
,(@PraantID,'FANS',2)
,(@PraantID,'Saptahik Vivek',2)
,(@PraantID,'Vishwa Hindu Parishad',2)
,(@PraantID,'Bhatake Vimukta Vikas Pratishthan',2)
,(@PraantID,'Sagari Suraksha Manch',2)
,(@PraantID,'Samajik Samarasata Manch',2)
,(@PraantID,'Krida Bharati',2)

,(@PraantID,'Bharatiya Janata Party',2)
,(@PraantID,'Rashtriya Sikh Sangat',2)
,(@PraantID,'Bharatiya Shikshan Mandal',2)
,(@PraantID,'Samata Parishad',2)
,(@PraantID,'Akhil Bharatiya Vanawasi Kalyan Ashram',2)
,(@PraantID,'Sanskrut Bharati',2)
,(@PraantID,'Akhil Bharatiya Vidyarthi Parishad',2)
,(@PraantID,'HSSF Hindu Adhyatmik And Sewa Fair',2)
,(@PraantID,'Vidya Bharati',2)
,(@PraantID,'Shiksha Sanskruti Utthan Nyas',2)
,(@PraantID,'Maharashtra Rajya Shikshak Parishad',2)
,(@PraantID,'Mukta',2)
,(@PraantID,'RSS Jankalyan Samiti',2)
,(@PraantID,'Bharat Vikas Parishad, Mumbai',2)
,(@PraantID,'Bharat Vikas Parishad, Konkan',2)
,(@PraantID,'HariSatsang Samiti',2)
,(@PraantID,'Arogya Bharati',2)
,(@PraantID,'Ayurvedik Vyaspith',2)
,(@PraantID,'Saksham',2)
,(@PraantID,'Vanabandhu Parishad',2)
,(@PraantID,'Samidha',2)
,(@PraantID,'NMO',2)
,(@PraantID,'Sanskar Bharati',2)
,(@PraantID,'Hindi Vivek',2)
,(@PraantID,'Bharatiya Kisan Sangh',2)
,(@PraantID,'Akhil Bharatiya Grahak Panchayat',2)
,(@PraantID,'Pradnya Pravah',2)
,(@PraantID,'Adhivakta Parishad',2)
,(@PraantID,'Itihas Sankalan Samiti',2)
,(@PraantID,'Vidnyan Bharati',2)
,(@PraantID,'Bharatiya Mazadoor Sangh',2)
,(@PraantID,'Laghu Udyog Bharati',2)
,(@PraantID,'Sahakhar Bharati',2)
,(@PraantID,'Swadeshi Jagaran Manch',2)
,(@PraantID,'FINS',2)
,(@PraantID,'Hindu Jagaran Manch',2)
,(@PraantID,'Poorva Sainik Sewa Parishad',2)
,(@PraantID,'Sagarputra Sangathan',2)
;

/* State Master Entries */
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('AP','37','ANDHRA PRADESH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('AS','18','ASSAM');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('AR','12','ARUNACHAL PRADESH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('GJ','24','GUJRAT');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('BR','10','BIHAR');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('HY','6','HARYANA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('HP','2','HIMACHAL PRADESH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('JK','1','JAMMU & KASHMIR');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('KA','29','KARNATAKA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('KL','32','KERALA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('MP','23','MADHYA PRADESH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('MH','27','MAHARASHTRA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('MN','14','MANIPUR');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('ML','17','MEGHALAYA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('MZ','15','MIZORAM');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('NL','13','NAGALAND');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('OR','21','ORISSA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('PB','3','PUNJAB');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('RJ','8','RAJASTHAN');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('SK','11','SIKKIM');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('TN','33','TAMIL NADU');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('TR','16','TRIPURA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('UP','9','UTTAR PRADESH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('WB','19','WEST BENGAL');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('GA','30','GOA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('PY','34','PUDUCHERRY');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('LD','31','LAKSHDWEEP');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('DD','26','DAMAN & DIU');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('DN','26','DADRA & NAGAR');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('CH','4','CHANDIGARH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('AN','35','ANDAMAN & NICOBAR');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('UK','5','Uttarakhand');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('JH','20','JHARKHAND');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('CT','22','CHATTISGARH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('TG','36','TELANGANA');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('LA','38','LADAKH');
INSERT INTO StateMaster(Code,GSTStateCode,StateName) VALUES ('DL','7','DELHI');

/* District Master Entries */
INSERT INTO DistrictMaster(StateID,PraantID,DistrictName) VALUES 
((SELECT StateID FROM StateMaster WHERE Code='MH'),1,'Mumbai Shahar')
,((SELECT StateID FROM StateMaster WHERE Code='MH'),1,'Mumbai Upanagar')
,((SELECT StateID FROM StateMaster WHERE Code='MH'),1,'Thane')
,((SELECT StateID FROM StateMaster WHERE Code='MH'),1,'Palghar')
,((SELECT StateID FROM StateMaster WHERE Code='MH'),1,'Raigad')
,((SELECT StateID FROM StateMaster WHERE Code='MH'),1,'Ratnagiri')
,((SELECT StateID FROM StateMaster WHERE Code='MH'),1,'Sindhudurga')
,((SELECT StateID FROM StateMaster WHERE Code='GA'),1,'Uttar Goa')
,((SELECT StateID FROM StateMaster WHERE Code='GA'),1,'Dakshin Goa');

/***********************************************************************/
/***********************************************************************/
/* Test Data */

Select @PraantID := PraantID from PraantMaster Where PraantCode = 'konkan';
Select @SanghaDaayitva := StaticID from StaticMaster Where PraantID=@PraantID AND EntityType='DaayitvaFor' AND Code='Sangha';
Select @GatividhiDaayitva := StaticID from StaticMaster Where PraantID=@PraantID AND EntityType='DaayitvaFor' AND Code='Gatividhi';
Select @AayaamDaayitva := StaticID from StaticMaster Where PraantID=@PraantID AND EntityType='DaayitvaFor' AND Code='Aayaam';
Select @AbhiyaanDaayitva := StaticID from StaticMaster Where PraantID=@PraantID AND EntityType='DaayitvaFor' AND Code='Abhiyaan';

insert into DaayitvaMaster(PraantID,DaayitvaName,DaayitvaForID,IsPravaasiDaayitva,ModifiedBy) values
(@PraantID,'Sanyojak',@AbhiyaanDaayitva,0,2),
(@PraantID,'Saha-Sanyojak',@AbhiyaanDaayitva,0,2),
(@PraantID,'Mukhya Shikshak',@SanghaDaayitva,0,2),
(@PraantID,'Kaaryavaah',@SanghaDaayitva,1,2),
(@PraantID,'Paalak',@SanghaDaayitva,0,2),
(@PraantID,'Gana Shikshak',@SanghaDaayitva,0,2),
(@PraantID,'Gata Naayak',@SanghaDaayitva,0,2),
(@PraantID,'Milan Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'Milan Saha-Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'Mandal Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'Mandal Saha-Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'Vasti Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'Vasti Saha-Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'Graam Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'Graam Saha-Pramukh',@SanghaDaayitva,0,2),
(@PraantID,'SanghaChaalak',@SanghaDaayitva,1,2),
(@PraantID,'Saha-SanghaChaalak',@SanghaDaayitva,1,2),
(@PraantID,'Saha-Kaaryavaah',@SanghaDaayitva,1,2),
(@PraantID,'Prachaarak',@SanghaDaayitva,1,2),
(@PraantID,'Saha-Prachaarak',@SanghaDaayitva,1,2),
(@PraantID,'Vistaarak',@SanghaDaayitva,1,2),
(@PraantID,'Vidyaarthi Vistaarak',@SanghaDaayitva,1,2),
(@PraantID,'Shaaririk Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Shaaririk Saha-Pramukh',@SanghaDaayitva,1,2),

(@PraantID,'Ghosh Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Ghosh Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Ghosh - Toli Sadasya',@SanghaDaayitva,1,2),

(@PraantID,'Bouddhik Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Bouddhik Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Vyavasthaa Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Vyavasthaa Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Kaaryaalay Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Kaaryaalay Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Sewa Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Sewa Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Sampark Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Sampark Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Prachaar Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Prachaar Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Baal Vidyaarthi Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Mahaavidyaalayeen Vidyaarthi Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Vyavasaayee Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Vyavasaayee Saha-Pramukh',@SanghaDaayitva,1,2),
(@PraantID,'Mukhya Maarg',@SanghaDaayitva,1,2),
(@PraantID,'Sadbhaav',@SanghaDaayitva,1,2),
(@PraantID,'Join RSS',@SanghaDaayitva,1,2),
(@PraantID,'Kaaryakaarini Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Nimantrit Sadasya',@SanghaDaayitva,1,2),

(@PraantID,'Bouddhik Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Shaaririk Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Vyavasthaa Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Sewa Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Sampark Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Prachaar Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Baal Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Mahaavidyaalayeen Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Vyavasaayee Vibhaag - Toli Sadasya',@SanghaDaayitva,1,2),
(@PraantID,'Toli Sadasya',@SanghaDaayitva,1,2);

insert into DaayitvaMaster(PraantID,DaayitvaName,DaayitvaForID,IsPravaasiDaayitva,ModifiedBy)
values(@PraantID,'Sanyojak',@GatividhiDaayitva,0,2),
(@PraantID,'Saha-Sanyojak',@GatividhiDaayitva,0,2),
(@PraantID,'Gatividhi Pramukh',@GatividhiDaayitva,0,2),
(@PraantID,'Nidhi Pramukh',@GatividhiDaayitva,0,2),
(@PraantID,'Vidhi Pramukh',@GatividhiDaayitva,0,2),
(@PraantID,'Sanskruti Pramukh',@GatividhiDaayitva,0,2),
(@PraantID,'Prashaasakeey Sampark Pramukh',@GatividhiDaayitva,0,2),
(@PraantID,'Pariyojanaa Pramukh',@GatividhiDaayitva,0,2),
(@PraantID,'Dharma Rakshaa Samiti Pramukh',@GatividhiDaayitva,0,2),
(@PraantID,'Dharma Rakshaa Samiti Sadasya',@GatividhiDaayitva,0,2),
(@PraantID,'Anya',@GatividhiDaayitva,0,2),
(@PraantID,'Aayaam Pramukh',@AayaamDaayitva,0,2),
(@PraantID,'Aayaam Saha-Pramukh',@AayaamDaayitva,0,2);

Select @English := StaticID from StaticMaster Where PraantID=@PraantID AND EntityType='PreferredLanguage' AND Code='English';
Select @Marathi := StaticID from StaticMaster Where PraantID=@PraantID AND EntityType='PreferredLanguage' AND Code='Marathi';

INSERT INTO SwayamsevakMaster(PraantID,FullName,MobileNumber,AppPassword,PreferredLanguageID,ModifiedBy) values
(@PraantID,'Gaurav Pradip Barve','0000000001','abcd',@English,2),
(@PraantID,'Vidyashankar Yadav','0000000002','abcd',@English,2),
(@PraantID,'Gorakhanath Giri','0000000003','abcd',@English,2),
(@PraantID,'Pramod Gupta','0000000004','abcd',@English,2),
(@PraantID,'Nikhil Anil Joshi','1111111111','abcd',@English,2),
(@PraantID,'Kiran Jayant Dharmadhikari','1111111112','abcd',@English,2),
(@PraantID,'Munnalaal Bhalairam Saroj','1111111113','abcd',@English,2),
(@PraantID,'Ramnath Chandrabhaan Sarovar','1111111114','abcd',@English,2),
(@PraantID,'Ravindra Krushna Jadhav','2222222221','abcd',@English,2),
(@PraantID,'Dipak Tukaram Gavas','2222222222','abcd',@English,2),
(@PraantID,'Shashank Sampat Sakpal','2222222223','abcd',@English,2),
(@PraantID,'Vasant Gogate','2222222224','abcd',@English,2),
(@PraantID,'Shirish Yadav','2222222225','abcd',@English,2),
(@PraantID,'Jitendra Tank','2222222226','abcd',@English,2),
(@PraantID,'Vashistha Rushi Goswami','2222222227','abcd',@English,2),
(@PraantID,'Sadashiv Sitaram Kulkarni','3333333331','abcd',@English,2),
(@PraantID,'Milind Vishnu Karambelkar','3333333332','abcd',@English,2),
(@PraantID,'Chaitanya Vaasudev Kolhatkar','3333333333','abcd',@English,2),
(@PraantID,'Aravind Prabhakar Kalamatkar','3333333334','abcd',@English,2),
(@PraantID,'Sameer Harishchandra Nagavekar','3333333335','abcd',@English,2),
(@PraantID,'Shivaramkrushnan Narayan','3333333336','abcd',@English,2),
(@PraantID,'Sunil Sawant','3333333337','abcd',@English,2),
(@PraantID,'Vinay MadhusudanSoman','3333333338','abcd',@English,2),
(@PraantID,'Prakash Sahastrabuddhe','4444444441','abcd',@English,2),
(@PraantID,'Ramesh Sharma','4444444442','abcd',@English,2),
(@PraantID,'Vivek Dattaram Sawant','4444444443','abcd',@English,2),
(@PraantID,'Vilas Bhagwat','5555555551','abcd',@English,2),
(@PraantID,'Dipak Shah','5555555552','abcd',@English,2),
(@PraantID,'Viththal Dudhaappa Kambale','6666666661','abcd',@English,2),
(@PraantID,'Sharad Ogale','6666666662','abcd',@English,2);

INSERT INTO SwayamsevakDaayitva(PraantID,SwayamsevakID,DaayitvaID,LevelID,DaayitvaGeoUnitID,StartYear,IsCurrent,ModifiedBy) VALUES
(1,1,37,7,8,2017,1,2),
(1,10,2,6,13,2017,1,2);

INSERT INTO SwayamsevakLinkedGeoUnit (PraantID,SwayamsevakID,LinkedVastiID,LinkedGraamID,LinkedShaakhaaID,StartYEar,IsCurrent,ModifiedBy) values
(1,1,19,null,27,1986,1,2);


insert into ShaakhaaMaster(PraantID,GeoUnitID,FrequencyID,DayOfWeek,DayOfMonth,VayogatID,Location,Timing,StatusID,ModifiedBy) values
(1,27,29,1,null,33,'Vijaynagar Society Ground','Morning 8-9',35,2)
,(1,28,28,null,null,33,'Sahar Gaon BMC Ground','Morning 6:30-7:30',35,2)
,(1,33,29,1,null,33,'Madhav Sanskar Kendra','Evening 9-10',35,2);
