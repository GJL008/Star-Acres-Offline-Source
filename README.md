# Star Acres Offline · Android ARM64

Здесь опубликован код неофициального порта Star Acres для проверки. Текущая версия **2.0.1-offline.3** (40). Прогресс и резервные копии хранятся на устройстве. APK этой версии не запрашивает разрешений Android, включая доступ к интернету.

[Изменения и результаты проверок](Audit/offline.3.md) · [Скрипт проверки APK](Tools/Verify-Apk.ps1) · [Контрольные суммы исключённых ресурсов](Audit/omitted-assets.sha256)

## Где смотреть

| Что проверить | Файлы |
| --- | --- |
| Разрешения и отключение облачной копии | [LauncherManifest.xml](Assets/Plugins/Android/LauncherManifest.xml) |
| Запуск и обработка запросов API | [BootController](Assets/Scripts/Assembly-CSharp/BootController.cs), [HTTPRequest2](Assets/Scripts/Assembly-CSharp/HTTPRequest2.cs) |
| Автосохранение, проверка данных и восстановление | [AutoSave](Assets/Scripts/Assembly-CSharp/AutoSave.cs), [LocalFarm](Assets/Scripts/Assembly-CSharp/LocalFarm.cs), [SaveDataManager](Assets/Scripts/Assembly-CSharp/SaveDataManager.cs) |
| Очередь готовки и рецепты | [ProcessingFacilityManager](Assets/Scripts/Assembly-CSharp/ProcessingFacilityManager.cs), [ProcessingFacilityUI2](Assets/Scripts/Assembly-CSharp/ProcessingFacilityUI2.cs) |
| Баланс рубинов и подтверждение расходов | [PlayerController](Assets/Scripts/Assembly-CSharp/PlayerController.cs), [UseRubyDialog](Assets/Scripts/Assembly-CSharp/UseRubyDialog.cs), [WebRequest](Assets/Scripts/Assembly-CSharp/WebRequest.cs) |
| Выдача семян и открытие товаров | [ShopDialog](Assets/Scripts/Assembly-CSharp/ShopDialog.cs), [GameController](Assets/Scripts/Assembly-CSharp/GameController.cs) |
| Настройки и режим 30/60 FPS | [ConfigDialog](Assets/Scripts/Assembly-CSharp/ConfigDialog.cs) |
| Параметры сборки Unity 6000.3.28f1 | [BuildStarAcres](Assets/Editor/BuildStarAcres.cs), [ProjectSettings](ProjectSettings) |

## Как проверить свой APK

Для Windows нужны PowerShell, JDK и Android SDK Build Tools. Замените пути на свои. Проверка проходит без установки и запуска игры.

```powershell
.\Tools\Verify-Apk.ps1 -Apk .\Star-Acres-Offline-arm64.apk -BuildTools 'D:\Android\Sdk\build-tools\36.0.0'
```

Скрипт сверяет SHA-256, подпись, пакет, разрешения, версию, ABI и уровни SDK. Для независимой проверки можно использовать `Get-FileHash`, `apksigner verify --verbose --print-certs`, `aapt dump permissions` и `aapt dump badging`.

| Проверка | Значение |
| --- | --- |
| Версия | 2.0.1-offline.3 (40), ARM64, min SDK 25, target SDK 36 |
| Пакет | `jp.colopl.nyankous.offline` |
| Размер | 47 091 672 байта |
| SHA-256 APK | `4c322974852b2d2863a911f0eed1cca30a770a6e53463d085ea8a39f2a3969f7` |
| SHA-256 сертификата подписи | `a21c785f6344dc018a2121dea59242f802029ed6faa490bc17211bdeb5ad7830` |

Совпадение SHA-256 подтверждает идентичность файла проверенной сборке. Оно само по себе не доказывает безопасность программы или её точное соответствие опубликованному коду.

## Состав публикации

В каталоге Assets находятся 1 490 файлов C# проекта, 18 шейдеров и два XML. Также опубликованы настройки Unity и [генератор замещающих иконок](Tools/OfflineIcons.cs). Основой послужил код, восстановленный из APK. Скрыты значения пяти старых констант в [AES.cs](Assets/Scripts/Assembly-CSharp/AES.cs), [Encryption.cs](Assets/Scripts/Assembly-CSharp/Encryption.cs) и [IOSFacebook.cs](Assets/Scripts/Assembly-CSharp/Facebook/IOSFacebook.cs). В исходниках остались старые сетевые классы, внешние ссылки и интеграции социальных сетей.

Сцены, игровые ресурсы, готовые сторонние DLL, ключ подписи и APK в публичную копию не включены. Без недостающих материалов собрать игру из этого репозитория нельзя. [Список из 3 821 файла](Audit/omitted-assets.sha256) позволяет сверить ресурсы собственной копии.

Права на материалы оригинальной игры принадлежат их правообладателям.
