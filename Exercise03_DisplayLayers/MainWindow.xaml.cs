using Esri.ArcGISRuntime;
using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Rasters;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Windows;


namespace geoPDF
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        #region データソース
        // 市区町村界のデータ（データの概要：https://www.arcgis.com/home/item.html?id=1b663a51d8684f90a7bbd2795baa2b53）
        private string _featureLayerPath = "https://services.arcgis.com/wlVTGRSYTzAbjjiC/arcgis/rest/services/all_Japan_shikuchoson/FeatureServer/0";
        
        // 標高サービス
        private string _elevationUrl = "https://elevation3d.arcgis.com/arcgis/rest/services/WorldElevation3D/Terrain3D/ImageServer";
        #endregion

        private string pdffilepath = @"pdf/テスト1.pdf";
        private string pdffilepath2 = @"pdf/テスト2.pdf";
        public MainWindow()
        {
            InitializeComponent();
            Initialize();

        }

        /// <summary>
        /// マップの作成
        /// </summary>
        public void Initialize()
        {

            // APIキーの設定
            ArcGISRuntimeEnvironment.ApiKey = ConfigurationManager.AppSettings["APIKey"];

            // MainWindow.xaml に名前空間参照を追加し、MapView (MyMapView) を定義する
            // Map オブジェクトをベースマップ（ArcGIS Online の道路地図）を指定して作成する
            Map myMap = new Map(BasemapStyle.ArcGISStreets);

            // 緯度、経度、スケールのパラメータを設定して、マップの初期表示位置を指定する
            // ここではUSGSのGeoPDFデータを使用した。場所はプエルトリコ
            Viewpoint initialViewpoint = new Viewpoint(18.33, -66.5, 1000000);
            myMap.InitialViewpoint = initialViewpoint;

            // Map オブジェクトを MapView にセットする
            MyMapView.Map = myMap;

            // ファイルからRasterを作成
            Raster myRasterFile = new Raster(pdffilepath);

            // RasterLayerの作成
            RasterLayer myRasterLayer = new RasterLayer(myRasterFile);

            // 操作レイヤーに追加
            MyMapView.Map.OperationalLayers.Add(myRasterLayer);

            // 別のRasterを作成
            Raster rasterFile2 = new Raster(pdffilepath2);

            // RasterLayerを作成
            RasterLayer rasterLayer2 = new RasterLayer(rasterFile2);

            // 操作レイヤーに追加
            MyMapView.Map.OperationalLayers.Add(rasterLayer2);

        }


    }
}
