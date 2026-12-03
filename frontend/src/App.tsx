import React from 'react';
import { MarketplaceProvider, useMarketplace } from './context/MarketplaceContext';
import { ToastContainer } from './components/ToastContainer';
import { Header } from './components/Header';
import { ExploreView } from './components/ExploreView';
import { SellerDashboard } from './components/SellerDashboard';
import { CollectionManager } from './components/CollectionManager';
import { WishlistView } from './components/WishlistView';
import { OrdersOffersView } from './components/OrdersOffersView';
import { ServiceCenterView } from './components/ServiceCenterView';
import { UserManagementView } from './components/UserManagementView';
import { RoleManagementView } from './components/RoleManagementView';
import { SellerOnboardingView } from './components/SellerOnboardingView';
import { SellerDecisionModal } from './components/SellerDecisionModal';
import { WatchDetailModal } from './components/WatchDetailModal';
import { SellerProfileModal } from './components/SellerProfileModal';
import { AddEditListingModal } from './components/AddEditListingModal';
import { AddCollectionWatchModal } from './components/AddCollectionWatchModal';
import { CheckoutModal } from './components/CheckoutModal';
import { SellerConnectChatModal } from './components/SellerConnectChatModal';
import { SellerConnectDownloadModal } from './components/SellerConnectDownloadModal';
import { LeaveReviewModal } from './components/LeaveReviewModal';
import { CompareDrawer } from './components/CompareDrawer';
import { ShieldCheck, Lock, Award, Heart, Smartphone } from 'lucide-react';

const MarketplaceApp: React.FC = () => {
  const { activeTab, isTabEnabled, isFeatureEnabled, setIsSellerAppModalOpen } = useMarketplace();

  return (
    <div className="min-h-screen bg-[#F5F2ED] text-[#1C1917] flex flex-col font-sans selection:bg-[#C5A880]/30 selection:text-[#1C1917]">
      {/* Primary Header */}
      <Header />

      {/* Main Content View Switcher */}
      <main className="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 pt-6">
        {activeTab === 'explore' && isTabEnabled('explore') && <ExploreView />}
        {activeTab === 'seller-hub' && isTabEnabled('seller-hub') && <SellerDashboard />}
        {activeTab === 'collection' && isTabEnabled('collection') && <CollectionManager />}
        {activeTab === 'wishlist' && isTabEnabled('wishlist') && <WishlistView />}
        {activeTab === 'orders' && isTabEnabled('orders') && <OrdersOffersView />}
        {activeTab === 'service-center' && isTabEnabled('service-center') && <ServiceCenterView />}
        {activeTab === 'user-management' && isTabEnabled('user-management') && <UserManagementView />}
        {activeTab === 'role-management' && isTabEnabled('role-management') && <RoleManagementView />}
        {activeTab === 'seller-onboarding' && isTabEnabled('seller-onboarding') && <SellerOnboardingView />}
        {!isTabEnabled(activeTab) && (
          <div className="py-20 text-center">
            <h3 className="text-lg font-bold text-[#1C1917]">Feature Unavailable</h3>
            <p className="text-sm text-[#78716C] mt-2">This feature is currently undergoing scheduled rollout.</p>
          </div>
        )}
      </main>

      {/* Footer */}
      <footer className="border-t border-[#E5DFD5] bg-[#EDE8E0]/70 py-10 mt-12 backdrop-blur-sm">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 flex flex-col md:flex-row items-center justify-between gap-6 text-xs text-[#78716C]">
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-[#2D2A26] text-[#F5F2ED] flex items-center justify-center font-serif text-sm font-bold shadow-sm">
              THC
            </div>
            <div>
              <span className="font-serif font-bold text-[#1C1917] tracking-widest text-sm">THC</span>
              <p className="text-[11px] text-[#8C7D70]">The Heritage Club of timepiece Collectors & sellers</p>
            </div>
          </div>

          <div className="flex flex-wrap items-center justify-center gap-6 text-[#57534E]">
            <span className="flex items-center gap-1.5 font-medium">
              <ShieldCheck className="w-3.5 h-3.5 text-[#967139]" />
              Verified Authenticity
            </span>
            <span className="flex items-center gap-1.5 font-medium">
              <Lock className="w-3.5 h-3.5 text-[#3D5A45]" />
              Insured Escrow Custody
            </span>
            <span className="flex items-center gap-1.5 font-medium">
              <Award className="w-3.5 h-3.5 text-[#967139]" />
              Buyer-Rated Sellers
            </span>
            <button
              id="footer-download-seller-app-btn"
              type="button"
              onClick={() => setIsSellerAppModalOpen(true)}
              className="flex items-center gap-1.5 font-semibold text-[#1C1917] hover:text-[#967139] transition-colors cursor-pointer"
            >
              <Smartphone className="w-3.5 h-3.5 text-[#967139]" />
              Get Seller Connect App (Android)
            </button>
          </div>

          <div className="text-[#8C7D70] text-center md:text-right font-mono text-[11px]">
            © {new Date().getFullYear()} THC The Heritage Club. All rights reserved.
          </div>
        </div>
      </footer>

      {/* Global Modals & Drawers */}
      <WatchDetailModal />
      <SellerProfileModal />
      {isFeatureEnabled('sellerHub') && <AddEditListingModal />}
      {isFeatureEnabled('collectorVault') && <AddCollectionWatchModal />}
      {isFeatureEnabled('ordersAndOffers') && <CheckoutModal />}
      <SellerConnectChatModal />
      <SellerConnectDownloadModal />
      {isFeatureEnabled('ordersAndOffers') && <LeaveReviewModal />}
      <CompareDrawer />

      {/* Mandatory Seller Decision Modal (Explicit close required - no toaster) */}
      <SellerDecisionModal />

      {/* Toast Notifications (Rendered last with high z-index to overlay all modals) */}
      <ToastContainer />
    </div>
  );
};

export default function App() {
  return (
    <MarketplaceProvider>
      <MarketplaceApp />
    </MarketplaceProvider>
  );
}
