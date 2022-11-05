using System;
using System.Collections.Generic;
using System.Web;
using BAL;
using DAL;
using System.Web.Caching;
using System.Data;

namespace NiyojakProdWeb
{
    public class CacheMaster
    {
        public static List<MenuMasterBAL> PopulateMenusByUser(Int32 UserID, Int32 PraantID)
        {
            string cacheName = "Menu" + UserID.ToString();
            List<MenuMasterBAL> lstMenu = null;

            if (HttpContext.Current.Cache[cacheName] != null)
            {
                //lstMenu = (List<MenuMasterBAL>)HttpContext.Current.Cache[cacheName];
                lstMenu = MenuMasterDAL.PopulateMenusByUser(UserID, PraantID);
                HttpContext.Current.Cache.Insert(cacheName, lstMenu);
            }
            else
            {
                //AggregateCacheDependency dependencies = new AggregateCacheDependency();

                //SqlCacheDependency dependency = null;

                //dependency = new SqlCacheDependency(Common.DBName, "MenuMaster");
                //dependencies.Add(dependency);

                //dependency = new SqlCacheDependency(Common.DBName, "PageMaster");
                //dependencies.Add(dependency);

                //dependency = new SqlCacheDependency(Common.DBName, "UserPage");
                //dependencies.Add(dependency);

                lstMenu = MenuMasterDAL.PopulateMenusByUser(UserID, PraantID);

                HttpContext.Current.Cache.Insert(cacheName, lstMenu);
            }
            return lstMenu;
        }

        public static List<StaticMasterBAL> GetStatics(string entityType)
        {
            BaseClass bc = new BaseClass();
            List<StaticMasterBAL> lstStatics = null;
            string cacheName = "StaticMaster" + entityType;

            if (HttpContext.Current.Cache[cacheName] != null)
            {
                lstStatics = ((List<StaticMasterBAL>)HttpContext.Current.Cache[cacheName]);
                //lstStatics = StaticMasterDAL.GetStatics((Int32)bc.UserDetails.PraantID, null, entityType, null, true);
                //HttpContext.Current.Cache.Insert(cacheName, lstStatics);
            }
            else
            {
                //SqlCacheDependency dependency = new SqlCacheDependency(Common.DBName, "StaticMaster");

                lstStatics = StaticMasterDAL.GetStatics((Int32)bc.UserDetails.PraantID, null, entityType, null, true);

                HttpContext.Current.Cache.Insert(cacheName, lstStatics);
            }
            return lstStatics;
        }

        public static DataTable GetStates()
        {
            DataTable dtGSTStateCode = null;
            string cacheName = "GSTStateCodes";

            if (HttpContext.Current.Cache[cacheName] != null)
            {
                dtGSTStateCode = (DataTable)HttpContext.Current.Cache[cacheName];
                //dtGSTStateCode = GSTStateCodeDAL.GetStates();

                //HttpContext.Current.Cache.Insert(cacheName, dtGSTStateCode);
            }
            else
            {
                //SqlCacheDependency dependency = new SqlCacheDependency(Common.DBName, "GSTStateCode");

                dtGSTStateCode = GSTStateCodeDAL.GetStates();

                HttpContext.Current.Cache.Insert(cacheName, dtGSTStateCode);
            }
            return dtGSTStateCode;
        }

        public static DataTable GetModules()
        {
            DataTable dtModule = null;
            string cacheName = "ModuleMaster";

            if (HttpContext.Current.Cache[cacheName] != null)
            {
                dtModule = (DataTable)HttpContext.Current.Cache[cacheName];
            }
            else
            {
                SqlCacheDependency dependency = new SqlCacheDependency(Common.DBName, "ModuleMaster");

                dtModule = ModuleMasterDAL.PopulateModuleMaster();

                HttpContext.Current.Cache.Insert(cacheName, dtModule, dependency);
            }
            return dtModule;
        }
    }
}