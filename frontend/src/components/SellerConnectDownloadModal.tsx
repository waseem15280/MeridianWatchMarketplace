import React, { useEffect, useState } from 'react';
import { useMarketplace } from '../context/MarketplaceContext';
import {
  X,
  Smartphone,
  Download,
  ShieldCheck,
  CheckCircle2,
  Copy,
  Check,
  Apple,
  ExternalLink
} from 'lucide-react';
import { motion, AnimatePresence } from 'motion/react';

interface VersionManifest {
  version: string;
  versionCode: number;
  apkUrl: string;
  releaseNotes?: string;
}

export const SellerConnectDownloadModal: React.FC = () => {
  const { isSellerAppModalOpen, setIsSellerAppModalOpen, showToast } = useMarketplace();
  const [manifest, setManifest] = useState<VersionManifest>({
    version: '1.2.0',
    versionCode: 2,
    apkUrl: '/downloads/application-V1.2.apk',
    releaseNotes: 'Updated Android release of Seller Connect for The Heritage Club.'
  });
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    if (!isSellerAppModalOpen) return;
    fetch('/downloads/seller-connect-version.json', { cache: 'no-store' })
      .then((res) => (res.ok ? res.json() : null))
      .then((data) => {
        if (data && data.apkUrl) {
          setManifest(data);
        }
      })
      .catch(() => {});
  }, [isSellerAppModalOpen]);

  useEffect(() => {
    if (!isSellerAppModalOpen) return;
    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setIsSellerAppModalOpen(false);
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [isSellerAppModalOpen, setIsSellerAppModalOpen]);

  const fullApkUrl =
    typeof window !== 'undefined'
      ? `${window.location.origin}${manifest.apkUrl}`
      : `https://thcwatches.com${manifest.apkUrl}`;

  const handleCopyUrl = async () => {
    try {
      await navigator.clipboard.writeText(fullApkUrl);
      setCopied(true);
      showToast('Link Copied', 'APK download link copied to clipboard.', 'success');
      setTimeout(() => setCopied(false), 2000);
    } catch {}
  };

  return (
    <AnimatePresence>
      {isSellerAppModalOpen && (
        <div
          id="seller-app-download-modal-backdrop"
          className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-[#1C1917]/60 backdrop-blur-sm"
          onClick={() => setIsSellerAppModalOpen(false)}
        >
          <motion.div
            initial={{ opacity: 0, scale: 0.96, y: 12 }}
            animate={{ opacity: 1, scale: 1, y: 0 }}
            exit={{ opacity: 0, scale: 0.96, y: 12 }}
            transition={{ duration: 0.2 }}
            onClick={(e) => e.stopPropagation()}
            className="w-full max-w-lg bg-[#FAF8F5] border border-[#E5DFD5] rounded-3xl shadow-2xl overflow-hidden"
          >
            {/* Header */}
            <div className="p-6 bg-[#1C1917] text-[#FAF8F5] flex items-center justify-between">
              <div className="flex items-center gap-3">
                <div className="w-11 h-11 rounded-2xl bg-[#2D2A26] border border-[#C5A880]/40 flex items-center justify-center">
                  <Smartphone className="w-5 h-5 text-[#C5A880]" />
                </div>
                <div>
                  <h2 className="text-lg font-serif font-bold">Seller Connect Mobile App</h2>
                  <p className="text-xs text-[#C5A880]">
                    Direct Download • v{manifest.version} (Android APK)
                  </p>
                </div>
              </div>
              <button
                onClick={() => setIsSellerAppModalOpen(false)}
                className="p-2 rounded-xl bg-[#2D2A26] text-[#FAF8F5]/70 hover:text-[#FAF8F5] transition-colors"
                aria-label="Close"
              >
                <X className="w-4 h-4" />
              </button>
            </div>

            {/* Body */}
            <div className="p-6 space-y-5">
              <p className="text-xs text-[#57534E] leading-relaxed">
                Receive instant buyer inquiry notifications, reply to collectors live, share UPI QR codes, and manage your seller profile directly from your Android phone — no Play Store required.
              </p>

              {/* Primary Android APK Download */}
              <div className="p-4 rounded-2xl bg-[#FFFFFF] border border-[#E5DFD5] space-y-3 shadow-2xs">
                <div className="flex items-center justify-between">
                  <span className="text-xs font-bold text-[#1C1917] flex items-center gap-1.5">
                    <ShieldCheck className="w-4 h-4 text-[#3D5A45]" />
                    Android Direct Installer (.apk)
                  </span>
                  <span className="text-[11px] font-mono px-2 py-0.5 rounded-full bg-[#3D5A45]/10 text-[#3D5A45] font-semibold">
                    v{manifest.version}
                  </span>
                </div>

                <a
                  id="download-seller-connect-apk-btn"
                  href={manifest.apkUrl}
                  download="seller-connect.apk"
                  className="w-full bg-[#1C1917] hover:bg-[#2D2A26] text-[#FAF8F5] font-bold py-3 px-4 rounded-xl text-xs transition-colors flex items-center justify-center gap-2 shadow-sm"
                >
                  <Download className="w-4 h-4 text-[#C5A880]" />
                  <span>Download Seller Connect APK</span>
                </a>

                {/* Copyable URL for mobile */}
                <div className="flex items-center gap-2 bg-[#FAF8F5] border border-[#E5DFD5] rounded-xl px-3 py-2">
                  <ExternalLink className="w-3.5 h-3.5 text-[#78716C] shrink-0" />
                  <span className="text-[11px] font-mono text-[#57534E] truncate flex-1">
                    {fullApkUrl}
                  </span>
                  <button
                    type="button"
                    onClick={handleCopyUrl}
                    className="text-[11px] font-semibold text-[#967139] hover:text-[#78592A] flex items-center gap-1 shrink-0"
                  >
                    {copied ? <Check className="w-3.5 h-3.5 text-[#3D5A45]" /> : <Copy className="w-3.5 h-3.5" />}
                    <span>{copied ? 'Copied' : 'Copy'}</span>
                  </button>
                </div>
              </div>

              {/* 3-Step Install Guide */}
              <div className="space-y-2">
                <h3 className="text-xs font-bold uppercase tracking-wider text-[#78716C]">
                  Quick Android Install Steps
                </h3>
                <div className="space-y-1.5 text-xs text-[#57534E]">
                  <div className="flex items-start gap-2">
                    <CheckCircle2 className="w-4 h-4 text-[#967139] shrink-0 mt-0.5" />
                    <span>Open this link on your Android phone and tap <strong>Download Seller Connect APK</strong>.</span>
                  </div>
                  <div className="flex items-start gap-2">
                    <CheckCircle2 className="w-4 h-4 text-[#967139] shrink-0 mt-0.5" />
                    <span>Tap the downloaded file and allow <strong>Install unknown apps</strong> for your browser when prompted.</span>
                  </div>
                  <div className="flex items-start gap-2">
                    <CheckCircle2 className="w-4 h-4 text-[#967139] shrink-0 mt-0.5" />
                    <span>Tap <strong>Install</strong> and sign in with your THC Seller account.</span>
                  </div>
                </div>
              </div>

              {/* iOS Note */}
              <div className="p-3.5 rounded-xl bg-[#EDE8E0]/70 border border-[#DDD6CB] flex items-start gap-2.5 text-[11px] text-[#57534E]">
                <Apple className="w-4 h-4 text-[#1C1917] shrink-0 mt-0.5" />
                <div>
                  <strong className="text-[#1C1917]">Using iPhone / iOS?</strong> Apple restricts direct APK/IPA downloads from websites. Use Safari&apos;s <strong>Share → Add to Home Screen</strong> on <span className="font-mono">thcwatches.com</span> to access Seller Hub directly from your home screen.
                </div>
              </div>
            </div>
          </motion.div>
        </div>
      )}
    </AnimatePresence>
  );
};
