namespace FindXNative
{
    /// <summary>Turkish (default), English and German UI strings.</summary>
    public static class Localization
    {
        public static string Get(string key, string language)
        {
            bool en = language == "en";
            bool de = language == "de";
            switch (key)
            {
                case "tagline": return en ? "Fast. Simple. Find Everything." : de ? "Schnell. Einfach. Alles finden." : "Hızlı. Basit. Her Şeyi Bul.";
                case "placeholder": return en ? "Search files & folders...  Try: *.pdf, *.mp4, ext:png, folder:Games, size:>100MB" : de ? "Dateien und Ordner suchen...  Zum Beispiel: *.pdf, *.mp4, ext:png, folder:Games, size:>100MB" : "Dosya veya klasör ara...  (Örn: *.pdf, *.mp4, ext:png, folder:Games, size:>100MB)";
                case "rescan": return en ? "Rescan" : de ? "Neu scannen" : "Yeniden Tara";
                case "theme": return en ? "Theme" : de ? "Design" : "Tema";
                case "settings": return en ? "Settings" : de ? "Einstellungen" : "Ayarlar";
                case "case": return en ? "Case sensitive" : de ? "Groß-/Kleinschreibung" : "Büyük/küçük harf duyarlı";
                case "path": return en ? "Full path" : de ? "Vollständiger Pfad" : "Tam klasör yolunda ara";
                case "files": return en ? "Files only" : de ? "Nur Dateien" : "Sadece dosyalar";
                case "folders": return en ? "Folders only" : de ? "Nur Ordner" : "Sadece klasörler";
                case "clear": return en ? "Clear search (Esc)" : de ? "Suche löschen (Esc)" : "Aramayı temizle (Esc)";
                case "name": return en ? "Name" : de ? "Name" : "Ad";
                case "pathHeader": return en ? "Folder path" : de ? "Ordnerpfad" : "Klasör Yolu";
                case "size": return en ? "Size" : de ? "Größe" : "Boyut";
                case "type": return en ? "Type" : de ? "Typ" : "Tür";
                case "modified": return en ? "Modified" : de ? "Geändert" : "Değiştirilme";
                case "starting": return en ? "Starting..." : de ? "Wird gestartet..." : "Başlatılıyor...";
                case "ready": return en ? "Ready" : de ? "Bereit" : "Hazır";
                case "preparing": return en ? "Preparing..." : de ? "Wird vorbereitet..." : "Hazırlanıyor...";
                case "firstScan": return en ? "Starting the first scan..." : de ? "Erster Scan wird gestartet..." : "İlk tarama başlatılıyor...";
                case "scanningFiles": return en ? "Scanning files..." : de ? "Dateien werden gescannt..." : "Dosyalar taranıyor...";
                case "scanningBadge": return en ? "Scanning: {0:N0}" : de ? "Scan: {0:N0}" : "Taranıyor: {0:N0}";
                case "scanningDir": return en ? "Scanning ({0:N0}): {1}" : de ? "Scan ({0:N0}): {1}" : "Taranıyor ({0:N0}): {1}";
                case "readyCached": return en ? "{0:N0} files ready" : de ? "{0:N0} Dateien bereit" : "{0:N0} dosya hazır";
                case "indexed": return en ? "{0:N0} files indexed" : de ? "{0:N0} Dateien indexiert" : "{0:N0} dosya indekslendi";
                case "totalItems": return en ? "{0:N0} total items" : de ? "{0:N0} Einträge gesamt" : "{0:N0} toplam öğe";
                case "readyLive": return en ? "Ready • Watching live" : de ? "Bereit • Live überwacht" : "Hazır • Canlı izleniyor";
                case "cancelled": return en ? "Scan cancelled" : de ? "Scan abgebrochen" : "Tarama iptal edildi";
                case "results": return en ? "{0:N0} results" : de ? "{0:N0} Ergebnisse" : "{0:N0} sonuç";
                case "resultsMore": return en ? "{0:N0} results (showing first {1:N0})" : de ? "{0:N0} Ergebnisse (erste {1:N0})" : "{0:N0} sonuç (ilk {1:N0} gösteriliyor)";
                case "chipAll": return en ? "All" : de ? "Alle" : "Tümü";
                case "chipImages": return en ? "Images" : de ? "Bilder" : "Resimler";
                case "chipVideos": return en ? "Videos" : de ? "Videos" : "Videolar";
                case "chipMusic": return en ? "Music" : de ? "Musik" : "Müzik";
                case "chipPdf": return "PDF";
                case "chipDocs": return en ? "Documents" : de ? "Dokumente" : "Belgeler";
                case "chipApps": return en ? "Programs" : de ? "Programme" : "Programlar";
                case "chipArchives": return en ? "Archives" : de ? "Archive" : "Arşivler";
                case "chipLarge": return en ? "Large >100MB" : de ? "Groß >100MB" : "Büyük >100MB";
                case "chipToday": return en ? "Today" : de ? "Heute" : "Bugün";
                case "pathShort": return en ? "Path" : de ? "Pfad" : "Yol";
                case "filesShort": return en ? "Files" : de ? "Dateien" : "Dosya";
                case "foldersShort": return en ? "Folders" : de ? "Ordner" : "Klasör";
                case "folderWord": return en ? "FOLDER" : de ? "ORDNER" : "KLASÖR";
                case "fileWord": return en ? "FILE" : de ? "DATEI" : "DOSYA";
                case "open": return en ? "Open  (Enter)" : de ? "Öffnen  (Enter)" : "Aç  (Enter)";
                case "show": return en ? "Show in folder  (Ctrl+Enter)" : de ? "Im Ordner anzeigen  (Ctrl+Enter)" : "Klasörde Göster  (Ctrl+Enter)";
                case "copy": return en ? "Copy path  (Ctrl+C)" : de ? "Pfad kopieren  (Ctrl+C)" : "Yolu Kopyala  (Ctrl+C)";
                case "rename": return en ? "Rename  (F2)" : de ? "Umbenennen  (F2)" : "Yeniden Adlandır  (F2)";
                case "props": return en ? "Properties" : de ? "Eigenschaften" : "Özellikler";
                case "delete": return en ? "Delete  (Delete)" : de ? "Löschen  (Entf)" : "Sil  (Delete)";
                case "copied": return en ? "Path copied: {0}" : de ? "Pfad kopiert: {0}" : "Yol panoya kopyalandı: {0}";
                case "deleted": return en ? "Deleted: {0}" : de ? "Gelöscht: {0}" : "Silindi: {0}";
                case "renamed": return en ? "Renamed: {0}" : de ? "Umbenannt: {0}" : "Yeniden adlandırıldı: {0}";
                case "openFail": return en ? "Could not open:\n{0}" : de ? "Konnte nicht geöffnet werden:\n{0}" : "Açılamadı:\n{0}";
                case "folderFail": return en ? "Could not open folder:\n{0}" : de ? "Ordner konnte nicht geöffnet werden:\n{0}" : "Klasör açılamadı:\n{0}";
                case "deleteFail": return en ? "Could not delete:\n{0}" : de ? "Konnte nicht gelöscht werden:\n{0}" : "Silinemedi:\n{0}";
                case "renameFail": return en ? "Could not rename:\n{0}" : de ? "Konnte nicht umbenannt werden:\n{0}" : "Yeniden adlandırılamadı:\n{0}";
                case "confirmDelete": return en ? "Permanently delete this item?\n\n{0}" : de ? "Dieses Element dauerhaft löschen?\n\n{0}" : "Bu öğeyi kalıcı olarak silmek istediğinize emin misiniz?\n\n{0}";
                case "confirmTitle": return en ? "Confirm delete — FindX" : de ? "Löschen bestätigen — FindX" : "Silme Onayı — FindX";
                case "renameTitle": return en ? "Rename" : de ? "Umbenennen" : "Yeniden Adlandır";
                case "newName": return en ? "New name:" : de ? "Neuer Name:" : "Yeni ad:";
                case "ok": return en ? "OK" : de ? "OK" : "Tamam";
                case "cancel": return en ? "Cancel" : de ? "Abbrechen" : "İptal";
                case "propsBody": return en ? "Name: {0}\nType: {1}\nLocation: {2}\nFull path: {3}\nSize: {4}\nModified: {5}" : de ? "Name: {0}\nTyp: {1}\nOrt: {2}\nVollständiger Pfad: {3}\nGröße: {4}\nGeändert: {5}" : "Ad: {0}\nTür: {1}\nKonum: {2}\nTam Yol: {3}\nBoyut: {4}\nDeğiştirilme: {5}";
                case "propsTitle": return en ? "Properties — {0}" : de ? "Eigenschaften — {0}" : "Özellikler — {0}";
                case "folderSize": return en ? "Folder" : de ? "Ordner" : "Klasör";
                case "bytes": return en ? "bytes" : de ? "Bytes" : "bayt";
                case "settingsTitle": return en ? "FindX — Settings" : de ? "FindX — Einstellungen" : "FindX — Ayarlar";
                case "drives": return en ? "Drives to scan" : de ? "Zu scannende Laufwerke" : "Taranacak Sürücüler";
                case "driveLine": return en ? "{0} ({1}) — {2} free / {3}" : de ? "{0} ({1}) — {2} frei / {3}" : "{0} ({1}) — {2} boş / {3}";
                case "hidden": return en ? "Also index hidden system files" : de ? "Versteckte Systemdateien ebenfalls indexieren" : "Gizli sistem dosyalarını da indeksle";
                case "confirm": return en ? "Ask before deleting" : de ? "Vor dem Löschen nachfragen" : "Silmeden önce onay iste";
                case "excluded": return en ? "Excluded folders (one per line)" : de ? "Ausgeschlossene Ordner (einer pro Zeile)" : "Hariç Tutulan Klasörler (satır başına bir tane)";
                case "saveScan": return en ? "Save and scan" : de ? "Speichern und scannen" : "Kaydet ve Tara";
                default: return key;
            }
        }
    }
}
