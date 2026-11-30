import React, { useState } from 'react';
import { useMarketplace } from '../context/MarketplaceContext';
import editorialHeroBanner from '../assets/images/editorial-hero-banner.jpg';
import { WatchCard } from './WatchCard';
import { FilterSidebar } from './FilterSidebar';
import {
  SlidersHorizontal,
  Sparkles,
  ShieldCheck,
  Award,
  Layers,
  ArrowUpDown,
  Search,
  X,
  Store,
  Box,
  TrendingUp
} from 'lucide-react';

export const ExploreView: React.FC = () => {
  const {
    filteredListings,
    searchQuery,
    setSearchQuery,
    selectedBrand,
    setSelectedBrand,
    sortBy,
    setSortBy,
    resetFilters,
    setActiveTab,
    currentUser,
    isFeatureEnabled
  } = useMarketplace();

  const [mobileFilterOpen, setMobileFilterOpen] = useState(false);

  return (
    <div id="explore-view" className="space-y-5 pb-16">
      {/* Editorial Luxury Hero Banner */}
      <div className="relative rounded-2xl overflow-hidden bg-[#EDE8E0] border border-[#DDD6CB] p-4 md:p-5 shadow-sm">
        <div className="absolute inset-0 bg-gradient-to-r from-[#EDE8E0] via-[#EDE8E0]/92 to-transparent z-0 pointer-events-none" />
        <div
          className="absolute right-0 top-0 bottom-0 w-full md:w-1/2 opacity-35 bg-cover bg-center pointer-events-none"
          style={{
            backgroundImage: `url(${editorialHeroBanner})`
          }}
        />

        <div className="relative z-10 flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div className="max-w-2xl space-y-1.5">
            <div className="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full bg-[#C5A880]/25 border border-[#C5A880]/60 text-[#78592A] text-[11px] font-semibold">
              <Sparkles className="w-3 h-3 text-[#967139]" />
              <span>Expert Authenticity Check also available</span>
            </div>

            <h1 className="text-xl md:text-2xl font-bold tracking-tight text-[#1C1917] font-serif leading-snug">
              The Heritage Club of Sellers & Collectors: Show your timepieces with Confidence
            </h1>

            <p className="text-xs text-[#57534E] leading-snug">
              Trade rare vintage and modern timepieces directly between verified sellers and private collectors, backed by expert authentication and escrow protection (feature under development).
            </p>
          </div>

          {/* Quick action buttons */}
          {(isFeatureEnabled('sellerHub') || isFeatureEnabled('collectorVault')) && (
            <div className="flex flex-wrap items-center gap-2.5 shrink-0">
              {isFeatureEnabled('sellerHub') && (
                <button
                  id="hero-sell-watch-btn"
                  onClick={() => setActiveTab('seller-hub')}
                  className="bg-[#1C1917] hover:bg-[#2D2A26] text-[#FAF8F5] px-4 py-2 rounded-xl text-xs font-bold transition-colors flex items-center gap-2 shadow-sm"
                >
                  <Store className="w-3.5 h-3.5 text-[#C5A880]" />
                  <span>Seller Hub</span>
                </button>
              )}

              {isFeatureEnabled('collectorVault') && (
                <button
                  onClick={() => setActiveTab('collection')}
                  className="bg-[#FAF8F5] hover:bg-[#FFFFFF] text-[#1C1917] border border-[#D8D0C5] px-4 py-2 rounded-xl text-xs font-semibold transition-colors flex items-center gap-2 shadow-2xs"
                >
                  <Box className="w-3.5 h-3.5 text-[#967139]" />
                  <span>Manage Personal Vault</span>
                </button>
              )}
            </div>
          )}
        </div>

        {/* Feature Badges Ticker */}
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-2.5 mt-3.5 pt-3 border-t border-[#DDD6CB] relative z-10 text-xs">
          <div className="flex items-center gap-2">
            <ShieldCheck className="w-4 h-4 text-[#967139] shrink-0" />
            <div className="leading-tight">
              <span className="font-bold text-[#1C1917]">Contact with seller LIVE</span>
            </div>
          </div>

          <div className="flex items-center gap-2">
            <Award className="w-4 h-4 text-[#967139] shrink-0" />
            <div className="leading-tight">
              <span className="font-bold text-[#1C1917]">Verified Seller Ratings</span>
              <span className="text-[11px] text-[#78716C] block">Buyer reviews with authentic feedback</span>
            </div>
          </div>

          <div className="flex items-center gap-2">
            <Layers className="w-4 h-4 text-[#967139] shrink-0" />
            <div className="leading-tight">
              <span className="font-bold text-[#1C1917]">Personal Vault Manager</span>
              <span className="text-[11px] text-[#78716C] block">Show your collected timepieces</span>
            </div>
          </div>
        </div>
      </div>

      {/* Main Browse Section: Sidebar + Grid */}
      <div className="flex flex-col lg:flex-row gap-8 items-start">
        {/* Desktop Sidebar */}
        <div className="hidden lg:block w-72 shrink-0 sticky top-24">
          <FilterSidebar />
        </div>

        {/* Mobile Filter Trigger */}
        <div className="w-full lg:hidden flex items-center justify-between gap-3">
          <button
            onClick={() => setMobileFilterOpen(true)}
            className="flex items-center gap-2 bg-[#FFFFFF] border border-[#D8D0C5] px-4 py-2.5 rounded-xl text-xs font-semibold text-[#1C1917]"
          >
            <SlidersHorizontal className="w-4 h-4 text-[#967139]" />
            <span>Filters & Brands</span>
          </button>

          <div className="flex items-center gap-2">
            <span className="text-xs text-[#78716C] font-mono">
              {filteredListings.length} Timepieces
            </span>
          </div>
        </div>

        {/* Mobile Filter Modal */}
        {mobileFilterOpen && (
          <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/60 backdrop-blur-sm lg:hidden">
            <div className="w-full max-w-lg max-h-[85vh] overflow-y-auto bg-[#FAF8F5] border border-[#D8D0C5] rounded-3xl p-6 relative shadow-2xl">
              <div className="flex items-center justify-between pb-4 border-b border-[#E5DFD5] mb-4">
                <h3 className="text-sm font-serif font-bold text-[#1C1917] uppercase tracking-wider">
                  Filter Listings
                </h3>
                <button
                  onClick={() => setMobileFilterOpen(false)}
                  className="text-[#78716C] hover:text-[#1C1917]"
                >
                  <X className="w-5 h-5" />
                </button>
              </div>
              <FilterSidebar />
              <button
                onClick={() => setMobileFilterOpen(false)}
                className="w-full mt-4 bg-[#1C1917] text-[#FAF8F5] font-bold py-2.5 rounded-xl text-xs"
              >
                Apply Filters
              </button>
            </div>
          </div>
        )}

        {/* Right Content Area: Controls Bar + Cards Grid */}
        <div className="flex-1 min-w-0 space-y-6">
          {/* Controls Bar: Count, Search, Sort */}
          <div className="flex flex-col lg:flex-row lg:items-center justify-between gap-3 p-3.5 rounded-2xl bg-[#FFFFFF] border border-[#E5DFD5] shadow-2xs">
            <div className="flex items-center gap-3 flex-wrap">
              <span className="text-xs font-semibold text-[#57534E] font-mono">
                Showing <strong className="text-[#1C1917] font-bold">{filteredListings.length}</strong> timepieces
              </span>

              {/* Active Filter Tags */}
              {(selectedBrand !== 'All' || searchQuery) && (
                <div className="flex items-center gap-1.5 flex-wrap">
                  {selectedBrand !== 'All' && (
                    <span className="inline-flex items-center gap-1 text-[11px] font-semibold bg-[#EDE8E0] text-[#1C1917] px-2 py-0.5 rounded-lg border border-[#DDD6CB]">
                      {selectedBrand}
                      <button onClick={() => setSelectedBrand('All')}>
                        <X className="w-3 h-3 text-[#78716C] hover:text-[#1C1917]" />
                      </button>
                    </span>
                  )}

                  {searchQuery && (
                    <span className="inline-flex items-center gap-1 text-[11px] font-semibold bg-[#EDE8E0] text-[#1C1917] px-2 py-0.5 rounded-lg border border-[#DDD6CB]">
                      "{searchQuery}"
                      <button onClick={() => setSearchQuery('')}>
                        <X className="w-3 h-3 text-[#78716C] hover:text-[#1C1917]" />
                      </button>
                    </span>
                  )}

                  <button
                    onClick={resetFilters}
                    className="text-[11px] text-[#967139] hover:underline ml-1 font-semibold"
                  >
                    Clear All
                  </button>
                </div>
              )}
            </div>

            <div className="flex flex-col sm:flex-row sm:items-center gap-2.5 flex-1 lg:justify-end">
              {/* Search Box */}
              <form
                onSubmit={(e) => e.preventDefault()}
                className="relative flex-1 sm:max-w-xs"
              >
                <Search className="w-3.5 h-3.5 absolute left-3 top-1/2 -translate-y-1/2 text-[#78716C] pointer-events-none" />
                <input
                  id="global-search-input"
                  type="text"
                  value={searchQuery}
                  onChange={(e) => setSearchQuery(e.target.value)}
                  placeholder="Search ..."
                  className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl pl-8 pr-14 py-1.5 text-xs text-[#1C1917] placeholder:text-[#8C7D70] focus:outline-none focus:border-[#967139] focus:ring-1 focus:ring-[#967139]/30 transition-all"
                />
                {searchQuery && (
                  <button
                    type="button"
                    onClick={() => setSearchQuery('')}
                    className="absolute right-2.5 top-1/2 -translate-y-1/2 text-[11px] text-[#78716C] hover:text-[#1C1917] font-medium"
                  >
                    Clear
                  </button>
                )}
              </form>

              {/* Sort Selector */}
              <div className="flex items-center gap-2 shrink-0">
                <ArrowUpDown className="w-3.5 h-3.5 text-[#78716C]" />
                <label className="text-xs text-[#78716C] font-semibold">Sort By:</label>
                <select
                  id="sort-select"
                  value={sortBy}
                  onChange={(e) => setSortBy(e.target.value as any)}
                  className="bg-[#FAF8F5] border border-[#D8D0C5] text-[#1C1917] text-xs rounded-xl px-3 py-1.5 focus:outline-none focus:border-[#967139]"
                >
                  <option value="newest">Recently Listed (Newest)</option>
                  <option value="featured">Featured & Verified</option>
                  <option value="price-asc">Price: Low to High</option>
                  <option value="price-desc">Price: High to Low</option>
                  <option value="year-desc">Year: Modern to Vintage</option>
                  <option value="rating">Top Seller Rating</option>
                </select>
              </div>
            </div>
          </div>

          {/* Listings Grid */}
          {filteredListings.length === 0 ? (
            <div className="p-16 text-center bg-[#FFFFFF] rounded-3xl border border-[#E5DFD5] space-y-4">
              <div className="w-14 h-14 rounded-2xl bg-[#EDE8E0] text-[#78716C] mx-auto flex items-center justify-center">
                <Search className="w-7 h-7" />
              </div>
              <h3 className="text-base font-serif font-bold text-[#1C1917]">No Timepieces Found</h3>
              <p className="text-xs text-[#78716C] max-w-sm mx-auto">
                No active listings match your current search and filter criteria. Try adjusting your filters or search keywords.
              </p>
              <button
                onClick={resetFilters}
                className="bg-[#1C1917] text-[#FAF8F5] font-bold px-4 py-2 rounded-xl text-xs hover:bg-[#2D2A26] transition-colors"
              >
                Reset All Filters
              </button>
            </div>
          ) : (
            <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-3 gap-6">
              {filteredListings.map((watch) => (
                <WatchCard key={watch.id} watch={watch} />
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
